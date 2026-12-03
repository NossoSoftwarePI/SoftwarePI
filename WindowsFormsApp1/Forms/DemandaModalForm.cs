using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using WindowsFormsApp1.Database;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Security;

namespace WindowsFormsApp1.Forms
{
    public partial class DemandaModalForm : Form
    {
        private static readonly CultureInfo Brasil = CultureInfo.GetCultureInfo("pt-BR");

        // Aceita 1500, 1500,50 e 1.500,50; recusa 1500.50, que o padrão brasileiro leria como 150050
        private static readonly Regex FormatoValor = new Regex(
            @"^(\d{1,3}(\.\d{3})+|\d+)(,\d{1,2})?$", RegexOptions.None, ValidadorEntrada.LimiteRegex);

        private readonly int? _demandaId;
        private Demanda _demanda;

        /// <param name="demandaId">Null para criar uma nova demanda.</param>
        public DemandaModalForm(int? demandaId)
        {
            InitializeComponent();
            ThemeHelper.Aplicar(this);
            _demandaId = demandaId;
        }

        private void DemandaModalForm_Load(object sender, EventArgs e)
        {
            try
            {
                Funcionario usuario = SessionManager.ExigirUsuario();

                cmbStatus.Items.AddRange(new object[] { Demanda.StatusNaFila, Demanda.StatusEmProgresso, Demanda.StatusConcluida });
                cmbSetor.DisplayMember = "Nome";
                cmbSetor.ValueMember = "Id";
                cmbSetor.DataSource = ListarSetores();

                // Só o administrador escolhe ou muda o setor de uma demanda
                cmbSetor.Enabled = usuario.IsAdmin;

                if (_demandaId == null)
                {
                    PrepararNova(usuario);
                    return;
                }

                // Busca de novo no banco: a demanda de outro setor não abre, mesmo com o Id certo
                _demanda = BuscarDemanda(_demandaId.Value);
                if (_demanda == null)
                {
                    throw new UnauthorizedAccessException(
                        "Acesso negado: esta demanda não pertence ao seu setor ou não existe mais.");
                }

                PrepararEdicao();
            }
            catch (Exception erro)
            {
                DialogHelper.MostrarErro(this, erro);
                Close();
            }
        }

        private void DemandaModalForm_Shown(object sender, EventArgs e)
        {
            txtAssunto.Focus();
        }

        private void PrepararNova(Funcionario usuario)
        {
            lblTitulo.Text = "Nova demanda";
            cmbSetor.SelectedValue = usuario.SetorId;
            cmbStatus.SelectedItem = Demanda.StatusNaFila;
            cmbStatus.Enabled = false;
            dtpPrazo.Value = DateTime.Today.AddDays(7);
            btnExcluir.Visible = false;
        }

        private void PrepararEdicao()
        {
            lblTitulo.Text = "Editar demanda #" + _demanda.Id;
            txtAssunto.Text = _demanda.Titulo;
            txtDescricao.Text = _demanda.Descricao;
            txtCliente.Text = _demanda.Cliente;
            txtEmail.Text = _demanda.EmailCliente;
            txtTelefone.Text = _demanda.TelefoneCliente;
            txtOrcamento.Text = _demanda.Orcamento.ToString("N2", Brasil);
            dtpPrazo.Value = _demanda.Prazo;
            cmbSetor.SelectedValue = _demanda.SetorId;
            cmbStatus.SelectedItem = _demanda.Status;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                Demanda demanda = LerFormulario();
                if (_demanda == null)
                {
                    if (demanda.Prazo.Date < DateTime.Today)
                    {
                        throw new ArgumentException("O prazo não pode estar no passado.");
                    }
                    InserirDemanda(demanda);
                }
                else
                {
                    demanda.Id = _demanda.Id;
                    AtualizarDemanda(demanda);
                }
                Close();
            }
            catch (Exception erro)
            {
                DialogHelper.MostrarErro(this, erro);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (!DialogHelper.Confirmar(this, "Excluir a demanda \"" + _demanda.Titulo + "\"?"))
            {
                return;
            }

            try
            {
                ExcluirDemanda(_demanda.Id);
                Close();
            }
            catch (Exception erro)
            {
                DialogHelper.MostrarErro(this, erro);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private Demanda LerFormulario()
        {
            string valor = txtOrcamento.Text.Replace("R$", string.Empty).Trim();
            decimal orcamento;
            if (!ValidadorEntrada.CombinaComFormato(FormatoValor, valor) || !decimal.TryParse(valor, NumberStyles.Number, Brasil, out orcamento))
            {
                throw new ArgumentException("Informe o orçamento, por exemplo 1.500,00.");
            }

            return new Demanda
            {
                Titulo = txtAssunto.Text,
                Descricao = txtDescricao.Text,
                Cliente = txtCliente.Text,
                EmailCliente = txtEmail.Text,
                TelefoneCliente = txtTelefone.Text,
                Orcamento = orcamento,
                Prazo = dtpPrazo.Value.Date,
                Status = (string)cmbStatus.SelectedItem,
                SetorId = (int)cmbSetor.SelectedValue
            };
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

        /// <summary>Retorna null se a demanda não existir ou for de outro setor.</summary>
        private static Demanda BuscarDemanda(int id)
        {
            Funcionario usuario = SessionManager.ExigirUsuario();

            const string sql = @"
                select id, setor_id, titulo, descricao, cliente, email_cliente, telefone_cliente, orcamento, prazo, status
                from demandas
                where id = @id
                  and excluido_em is null
                  and (setor_id = @setor_id or @is_admin = true)";

            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@setor_id", usuario.SetorId);
                comando.Parameters.AddWithValue("@is_admin", usuario.IsAdmin);

                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (!leitor.Read())
                    {
                        return null;
                    }

                    return new Demanda
                    {
                        Id = leitor.GetInt32("id"),
                        SetorId = leitor.GetInt32("setor_id"),
                        Titulo = leitor.GetString("titulo"),
                        Descricao = leitor.IsDBNull(leitor.GetOrdinal("descricao")) ? null : leitor.GetString("descricao"),
                        Cliente = leitor.GetString("cliente"),
                        EmailCliente = leitor.GetString("email_cliente"),
                        TelefoneCliente = leitor.GetString("telefone_cliente"),
                        Orcamento = leitor.GetDecimal("orcamento"),
                        Prazo = leitor.GetDateTime("prazo"),
                        Status = leitor.GetString("status")
                    };
                }
            }
        }

        private static int InserirDemanda(Demanda demanda)
        {
            Funcionario usuario = SessionManager.ExigirUsuario();
            demanda.Validar();
            SessionManager.GarantirAcessoAoSetor(demanda.SetorId);

            const string sql = @"
                insert into demandas
                    (setor_id, titulo, descricao, cliente, email_cliente, telefone_cliente, orcamento, prazo,
                     criado_por, alterado_por)
                values
                    (@novo_setor, @titulo, @descricao, @cliente, @email, @telefone, @orcamento, @prazo,
                     @usuario, @usuario)";

            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlTransaction transacao = conexao.BeginTransaction())
            using (MySqlCommand comando = new MySqlCommand(sql, conexao, transacao))
            {
                AdicionarCampos(comando, demanda);
                comando.Parameters.AddWithValue("@usuario", usuario.Id);
                comando.ExecuteNonQuery();
                int id = (int)comando.LastInsertedId;

                ConnectionManager.RegistrarLog(conexao, transacao, new LogAuditoria
                {
                    FuncionarioId = usuario.Id,
                    DemandaId = id,
                    Acao = LogAuditoria.CriarDemanda,
                    Descricao = usuario.Email + " criou a demanda #" + id
                });

                transacao.Commit();
                return id;
            }
        }

        private static void AtualizarDemanda(Demanda demanda)
        {
            Funcionario usuario = SessionManager.ExigirUsuario();
            demanda.Validar();

            // O setor conferido é o que está no banco, nunca o que veio da tela
            Demanda atual = LerEstadoAtual(demanda.Id);
            SessionManager.GarantirAcessoAoSetor(atual.SetorId);

            if (!usuario.IsAdmin && demanda.SetorId != atual.SetorId)
            {
                throw new UnauthorizedAccessException("Acesso negado: só um administrador muda o setor de uma demanda.");
            }

            const string sql = @"
                update demandas
                set setor_id = @novo_setor,
                    titulo = @titulo,
                    descricao = @descricao,
                    cliente = @cliente,
                    email_cliente = @email,
                    telefone_cliente = @telefone,
                    orcamento = @orcamento,
                    prazo = @prazo,
                    status = @status,
                    alterado_por = @usuario,
                    atualizado_em = utc_timestamp()
                where id = @id
                  and excluido_em is null
                  and (setor_id = @setor_id or @is_admin = true)";

            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlTransaction transacao = conexao.BeginTransaction())
            using (MySqlCommand comando = new MySqlCommand(sql, conexao, transacao))
            {
                AdicionarCampos(comando, demanda);
                comando.Parameters.AddWithValue("@status", demanda.Status);
                comando.Parameters.AddWithValue("@usuario", usuario.Id);
                comando.Parameters.AddWithValue("@id", demanda.Id);
                comando.Parameters.AddWithValue("@setor_id", usuario.SetorId);
                comando.Parameters.AddWithValue("@is_admin", usuario.IsAdmin);
                GarantirLinhaAlterada(comando.ExecuteNonQuery());

                ConnectionManager.RegistrarLog(conexao, transacao, new LogAuditoria
                {
                    FuncionarioId = usuario.Id,
                    DemandaId = demanda.Id,
                    Acao = LogAuditoria.EditarDemanda,
                    Descricao = usuario.Email + " editou a demanda #" + demanda.Id
                });

                if (demanda.Status != atual.Status)
                {
                    ConnectionManager.RegistrarLog(conexao, transacao, new LogAuditoria
                    {
                        FuncionarioId = usuario.Id,
                        DemandaId = demanda.Id,
                        Acao = LogAuditoria.AlterarStatus,
                        Descricao = usuario.Email + " mudou a demanda #" + demanda.Id
                            + " de " + atual.Status + " para " + demanda.Status
                    });
                }

                transacao.Commit();
            }
        }

        /// <summary>Exclusão lógica: a demanda some da lista, mas continua no banco para a auditoria.</summary>
        private static void ExcluirDemanda(int id)
        {
            Funcionario usuario = SessionManager.ExigirUsuario();
            SessionManager.GarantirAcessoAoSetor(LerEstadoAtual(id).SetorId);

            const string sql = @"
                update demandas
                set excluido_em = utc_timestamp(),
                    alterado_por = @usuario,
                    atualizado_em = utc_timestamp()
                where id = @id
                  and excluido_em is null
                  and (setor_id = @setor_id or @is_admin = true)";

            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlTransaction transacao = conexao.BeginTransaction())
            using (MySqlCommand comando = new MySqlCommand(sql, conexao, transacao))
            {
                comando.Parameters.AddWithValue("@usuario", usuario.Id);
                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@setor_id", usuario.SetorId);
                comando.Parameters.AddWithValue("@is_admin", usuario.IsAdmin);
                GarantirLinhaAlterada(comando.ExecuteNonQuery());

                ConnectionManager.RegistrarLog(conexao, transacao, new LogAuditoria
                {
                    FuncionarioId = usuario.Id,
                    DemandaId = id,
                    Acao = LogAuditoria.ExcluirDemanda,
                    Descricao = usuario.Email + " excluiu a demanda #" + id
                });

                transacao.Commit();
            }
        }

        /// <summary>Lê setor e status direto do banco, sem filtro, para a checagem de acesso em C#.</summary>
        private static Demanda LerEstadoAtual(int id)
        {
            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlCommand comando = new MySqlCommand(
                "select setor_id, status from demandas where id = @id and excluido_em is null", conexao))
            {
                comando.Parameters.AddWithValue("@id", id);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (!leitor.Read())
                    {
                        throw new InvalidOperationException("Esta demanda não existe mais.");
                    }
                    return new Demanda { SetorId = leitor.GetInt32("setor_id"), Status = leitor.GetString("status") };
                }
            }
        }

        private static void GarantirLinhaAlterada(int linhas)
        {
            if (linhas == 0)
            {
                throw new UnauthorizedAccessException(
                    "Acesso negado: Você não tem permissão para alterar dados de outro setor.");
            }
        }

        private static void AdicionarCampos(MySqlCommand comando, Demanda demanda)
        {
            comando.Parameters.AddWithValue("@novo_setor", demanda.SetorId);
            comando.Parameters.AddWithValue("@titulo", demanda.Titulo);
            comando.Parameters.AddWithValue("@descricao", demanda.Descricao);
            comando.Parameters.AddWithValue("@cliente", demanda.Cliente);
            comando.Parameters.AddWithValue("@email", demanda.EmailCliente);
            comando.Parameters.AddWithValue("@telefone", demanda.TelefoneCliente);
            comando.Parameters.AddWithValue("@orcamento", demanda.Orcamento);
            comando.Parameters.AddWithValue("@prazo", demanda.Prazo.Date);
        }
    }
}
