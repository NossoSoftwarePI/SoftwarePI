using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using WindowsFormsApp1.Database;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Security;

namespace WindowsFormsApp1.Forms
{
    public partial class LoginForm : Form
    {
        // Mantém o tempo de resposta quando o e-mail não existe, sem revelar quais contas são válidas
        private const string SaltFicticio = "00000000000000000000000000000000";
        private const string HashFicticio = "0000000000000000000000000000000000000000000000000000000000000000";

        // Uma senha maior que isso nunca é válida: o limite evita gastar PBKDF2 com textos enormes
        private const int TamanhoMaximoSenhaLogin = 128;

        private readonly LoginBlocker _bloqueio = new LoginBlocker();

        public LoginForm() : this(false)
        {
        }

        /// <param name="sessaoExpirou">True quando a tela abre porque a sessão anterior expirou por inatividade.</param>
        public LoginForm(bool sessaoExpirou)
        {
            InitializeComponent();
            ThemeHelper.Aplicar(this);
            txtEmail.MaxLength = ValidadorEntrada.TamanhoMaximoEmail;
            txtSenha.MaxLength = TamanhoMaximoSenhaLogin;

            if (sessaoExpirou)
            {
                int minutos = (int)SessionManager.TempoLimiteInatividade.TotalMinutes;
                Shown += (origem, evento) => DialogHelper.Informar(this,
                    "Sua sessão foi encerrada após " + minutos + " minutos sem uso. Entre de novo para continuar.");
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (_bloqueio.EstaBloqueado)
            {
                return;
            }

            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text;

            if (email.Length == 0 || senha.Length == 0)
            {
                DialogHelper.Informar(this, "Informe o e-mail e a senha.");
                return;
            }

            if (email.Length > ValidadorEntrada.TamanhoMaximoEmail || senha.Length > TamanhoMaximoSenhaLogin)
            {
                // Entrada fora dos limites conta como falha comum, sem consultar o banco
                txtSenha.Clear();
                if (_bloqueio.RegistrarFalha())
                {
                    IniciarBloqueioDaTela();
                    return;
                }
                DialogHelper.Informar(this, "E-mail ou senha inválidos, ou conta bloqueada.");
                return;
            }

            try
            {
                Funcionario funcionario = Autenticar(email, senha);

                if (funcionario != null)
                {
                    txtSenha.Clear();
                    _bloqueio.RegistrarSucesso();
                    SessionManager.Iniciar(funcionario);
                    DialogResult = DialogResult.OK;
                    return;
                }

                txtSenha.Clear();

                if (_bloqueio.RegistrarFalha())
                {
                    IniciarBloqueioDaTela();
                    return;
                }

                txtSenha.Focus();
                // A mensagem é sempre igual, para não revelar o motivo real da falha
                DialogHelper.Informar(this, "E-mail ou senha inválidos, ou conta bloqueada.");
            }
            catch (Exception erro)
            {
                // A senha não fica no campo nem quando a tentativa falha por erro de conexão
                txtSenha.Clear();
                DialogHelper.MostrarErro(this, erro);
            }
        }

        private static Funcionario Autenticar(string email, string senha)
        {
            const string sql = @"
                select f.id, f.nome, f.email, f.cargo, f.setor_id, f.is_admin, f.ativo,
                       f.senha_hash, f.senha_salt, f.senha_iteracoes,
                       (f.bloqueado_ate is not null and f.bloqueado_ate > utc_timestamp()) as bloqueado,
                       s.nome as setor_nome
                from funcionarios f
                join setores s on s.id = f.setor_id
                where f.email = @email";

            using (MySqlConnection conexao = ConnectionManager.Abrir())
            {
                Funcionario funcionario = null;
                string hash = HashFicticio;
                string salt = SaltFicticio;
                int iteracoes = CryptoHelper.Iteracoes;
                bool podeEntrar = false;

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@email", email);
                    using (MySqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            funcionario = LerFuncionario(leitor);
                            hash = leitor.GetString("senha_hash");
                            salt = leitor.GetString("senha_salt");
                            iteracoes = leitor.GetInt32("senha_iteracoes");
                            podeEntrar = leitor.GetBoolean("ativo") && leitor.GetInt32("bloqueado") == 0;
                        }
                    }
                }

                // O login usa só o hash PBKDF2: não precisa da chave de criptografia nem decifra nada
                bool senhaCorreta = CryptoHelper.ConferirSenha(senha, salt, hash, iteracoes);

                if (funcionario != null && podeEntrar && senhaCorreta)
                {
                    RegistrarSucesso(conexao, funcionario);
                    return funcionario;
                }

                RegistrarFalha(conexao, email, funcionario);
                return null;
            }
        }

        private static Funcionario LerFuncionario(MySqlDataReader leitor)
        {
            // Polimorfismo: o objeto criado define a regra de acesso de quem entrou
            Funcionario funcionario = leitor.GetBoolean("is_admin") ? new Administrador() : new Funcionario();
            funcionario.Id = leitor.GetInt32("id");
            funcionario.Nome = leitor.GetString("nome");
            funcionario.Email = leitor.GetString("email");
            funcionario.Cargo = leitor.GetString("cargo");
            funcionario.SetorId = leitor.GetInt32("setor_id");
            funcionario.SetorNome = leitor.GetString("setor_nome");
            return funcionario;
        }

        private static void RegistrarSucesso(MySqlConnection conexao, Funcionario funcionario)
        {
            using (MySqlCommand comando = new MySqlCommand(
                "update funcionarios set tentativas_falhas = 0, bloqueado_ate = null where id = @id", conexao))
            {
                comando.Parameters.AddWithValue("@id", funcionario.Id);
                comando.ExecuteNonQuery();
            }

            ConnectionManager.RegistrarLog(conexao, null, new LogAuditoria
            {
                FuncionarioId = funcionario.Id,
                Acao = LogAuditoria.LoginOk,
                Descricao = "Login realizado por: " + funcionario.Email
            });
        }

        private static void RegistrarFalha(MySqlConnection conexao, string email, Funcionario funcionario)
        {
            // O MySQL avalia o set da esquerda para a direita, por isso bloqueado_ate vem antes do contador.
            // Este bloqueio fica no banco para continuar valendo se o programa for fechado.
            const string sql = @"
                update funcionarios
                set bloqueado_ate = if(tentativas_falhas + 1 >= @limite,
                                       date_add(utc_timestamp(), interval @segundos second), bloqueado_ate),
                    tentativas_falhas = if(tentativas_falhas + 1 >= @limite, 0, tentativas_falhas + 1)
                where email = @email
                  and (bloqueado_ate is null or bloqueado_ate <= utc_timestamp())";

            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@limite", LoginBlocker.LimiteTentativas);
                comando.Parameters.AddWithValue("@segundos", (int)LoginBlocker.TempoBloqueio.TotalSeconds);
                comando.Parameters.AddWithValue("@email", email);
                comando.ExecuteNonQuery();
            }

            ConnectionManager.RegistrarLog(conexao, null, new LogAuditoria
            {
                FuncionarioId = funcionario == null ? (int?)null : funcionario.Id,
                Acao = LogAuditoria.LoginFalha,
                Descricao = "Tentativa de login falha para o e-mail: " + email
            });
        }

        // ---------- Bloqueio de 1 minuto na tela ----------

        private void IniciarBloqueioDaTela()
        {
            AlternarCampos(false);
            lblBloqueio.Visible = true;
            AtualizarContagem();
            timerBloqueio.Start();
        }

        private void timerBloqueio_Tick(object sender, EventArgs e)
        {
            if (_bloqueio.EstaBloqueado)
            {
                AtualizarContagem();
                return;
            }

            timerBloqueio.Stop();
            lblBloqueio.Visible = false;
            AlternarCampos(true);
            txtEmail.Focus();
        }

        private void AtualizarContagem()
        {
            int segundos = (int)Math.Ceiling(_bloqueio.TempoRestante.TotalSeconds);
            lblBloqueio.Text = "Muitas tentativas. Tente novamente em " + segundos + "s.";
        }

        private void AlternarCampos(bool habilitado)
        {
            txtEmail.Enabled = habilitado;
            txtSenha.Enabled = habilitado;
            btnEntrar.Enabled = habilitado;
        }
    }
}
