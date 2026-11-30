using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using WindowsFormsApp1.Database;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Security;

namespace WindowsFormsApp1.Forms
{
    /// <summary>
    /// Cadastro de funcionário, só para administradores. A senha nunca vai ao banco em texto puro:
    /// - senha_hash recebe o PBKDF2, usado no login;
    /// - senha_cifrada recebe o AES-256-GCM, reversível com a chave (demonstração da criptografia).
    /// </summary>
    public partial class CadastroFuncionarioForm : Form
    {
        private const int ErroChaveDuplicada = 1062;

        public CadastroFuncionarioForm()
        {
            InitializeComponent();
            ThemeHelper.Aplicar(this);

            chkAdmin.BackColor = ThemeHelper.Superficie;
            chkAdmin.ForeColor = ThemeHelper.Texto;
            chkAdmin.CheckedState.FillColor = ThemeHelper.AzulCorporativo;
            chkAdmin.CheckedState.BorderColor = ThemeHelper.AzulCorporativo;
            chkAdmin.CheckedState.BorderRadius = 2;
            chkAdmin.CheckedState.BorderThickness = 0;
            chkAdmin.UncheckedState.FillColor = ThemeHelper.Superficie;
            chkAdmin.UncheckedState.BorderColor = ThemeHelper.TextoSecundario;
            chkAdmin.UncheckedState.BorderRadius = 2;
            chkAdmin.UncheckedState.BorderThickness = 2;
        }

        private void CadastroFuncionarioForm_Load(object sender, EventArgs e)
        {
            try
            {
                GarantirAdministrador();
                cmbSetor.DisplayMember = "Nome";
                cmbSetor.ValueMember = "Id";
                cmbSetor.DataSource = ListarSetores();
                cmbSetor.SelectedValue = SessionManager.ExigirUsuario().SetorId;
            }
            catch (Exception erro)
            {
                DialogHelper.MostrarErro(this, erro);
                Close();
            }
        }

        private void CadastroFuncionarioForm_Shown(object sender, EventArgs e)
        {
            txtNome.Focus();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txtNome.Text.Trim();
                string email = txtEmail.Text.Trim().ToLowerInvariant();
                string cargo = txtCargo.Text.Trim();
                string senha = txtSenha.Text;

                Validar(nome, email, cargo, senha, txtConfirmar.Text);

                InserirFuncionario(nome, email, cargo, (int)cmbSetor.SelectedValue, chkAdmin.Checked, senha);

                LimparSenhas();
                DialogHelper.Informar(this,
                    "Funcionário cadastrado. A senha foi gravada cifrada com AES-256-GCM e com hash PBKDF2.");
                DialogResult = DialogResult.OK;
            }
            catch (MySqlException erro) when (erro.Number == ErroChaveDuplicada)
            {
                DialogHelper.Informar(this, "Já existe um funcionário com este e-mail.");
            }
            catch (Exception erro)
            {
                DialogHelper.MostrarErro(this, erro);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparSenhas();
            Close();
        }

        private void LimparSenhas()
        {
            txtSenha.Clear();
            txtConfirmar.Clear();
        }

        private static void GarantirAdministrador()
        {
            if (!SessionManager.ExigirUsuario().IsAdmin)
            {
                throw new UnauthorizedAccessException("Acesso negado: só um administrador cadastra funcionários.");
            }
        }

        private static void Validar(string nome, string email, string cargo, string senha, string confirmacao)
        {
            if (!ValidadorEntrada.TextoValido(nome, ValidadorEntrada.TamanhoMaximoNome))
            {
                throw new ArgumentException("Informe o nome, com até " + ValidadorEntrada.TamanhoMaximoNome + " caracteres.");
            }
            if (!ValidadorEntrada.EmailValido(email))
            {
                throw new ArgumentException("Informe um e-mail válido, por exemplo nome@expedite.local.");
            }
            if (!ValidadorEntrada.TextoValido(cargo, ValidadorEntrada.TamanhoMaximoCargo))
            {
                throw new ArgumentException("Informe o cargo, com até " + ValidadorEntrada.TamanhoMaximoCargo + " caracteres.");
            }

            string problemaSenha = ValidadorEntrada.ValidarNovaSenha(senha);
            if (problemaSenha != null)
            {
                throw new ArgumentException(problemaSenha);
            }
            if (senha != confirmacao)
            {
                throw new ArgumentException("A confirmação não é igual à senha.");
            }
        }

        // ---------- Acesso ao banco: ADO.NET direto, sempre com parâmetros e blocos using ----------

        private static List<Setor> ListarSetores()
        {
            List<Setor> setores = new List<Setor>();
            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlCommand comando = new MySqlCommand("select id, nome from setores order by nome", conexao))
            using (MySqlDataReader leitor = comando.ExecuteReader())
            {
                while (leitor.Read())
                {
                    setores.Add(new Setor { Id = leitor.GetInt32("id"), Nome = leitor.GetString("nome") });
                }
            }
            return setores;
        }

        private static void InserirFuncionario(string nome, string email, string cargo, int setorId, bool isAdmin, string senha)
        {
            GarantirAdministrador();
            Funcionario usuario = SessionManager.ExigirUsuario();

            // 1. Hash para o login (irreversível)
            string salt = CryptoHelper.GerarSalt();
            string hash = CryptoHelper.GerarHashSenha(senha, salt, CryptoHelper.Iteracoes);

            // 2. CRIPTOGRAFIA: a senha é cifrada aqui, no aplicativo, antes de ir para o banco
            string senhaCifrada = CryptoService.Cifrar(senha, CryptoService.ContextoSenha(email));

            const string sql = @"
                insert into funcionarios
                    (setor_id, nome, email, senha_hash, senha_salt, senha_iteracoes, senha_cifrada, cargo, is_admin, criado_por)
                values
                    (@setor_id, @nome, @email, @senha_hash, @senha_salt, @senha_iteracoes, @senha_cifrada, @cargo, @is_admin, @criado_por)";

            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlTransaction transacao = conexao.BeginTransaction())
            {
                long novoId;
                using (MySqlCommand comando = new MySqlCommand(sql, conexao, transacao))
                {
                    comando.Parameters.AddWithValue("@setor_id", setorId);
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@senha_hash", hash);
                    comando.Parameters.AddWithValue("@senha_salt", salt);
                    comando.Parameters.AddWithValue("@senha_iteracoes", CryptoHelper.Iteracoes);
                    comando.Parameters.AddWithValue("@senha_cifrada", senhaCifrada);
                    comando.Parameters.AddWithValue("@cargo", cargo);
                    comando.Parameters.AddWithValue("@is_admin", isAdmin);
                    comando.Parameters.AddWithValue("@criado_por", usuario.Id);
                    comando.ExecuteNonQuery();
                    novoId = comando.LastInsertedId;
                }

                // O log nunca recebe a senha, nem cifrada
                ConnectionManager.RegistrarLog(conexao, transacao, new LogAuditoria
                {
                    FuncionarioId = usuario.Id,
                    Acao = LogAuditoria.CriarFuncionario,
                    Descricao = "Funcionário #" + novoId + " cadastrado: " + email
                        + (isAdmin ? " (administrador)" : string.Empty)
                });

                transacao.Commit();
            }
        }
    }
}
