using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using WindowsFormsApp1.Database;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Security;

namespace WindowsFormsApp1.Forms
{
    public partial class MainPageForm : Form
    {
        public MainPageForm()
        {
            InitializeComponent();
            ThemeHelper.Aplicar(this);

            colAcoes.LinkColor = ThemeHelper.AzulCorporativo;
            colAcoes.ActiveLinkColor = ThemeHelper.AzulClaro;
            colAcoes.VisitedLinkColor = ThemeHelper.AzulCorporativo;

            Funcionario usuario = SessionManager.ExigirUsuario();
            lblNome.Text = usuario.Nome;
            lblCargo.Text = usuario.Cargo;
            chipSetor.Text = usuario.IsAdmin ? usuario.SetorNome + " • Admin" : usuario.SetorNome;
            lblTitulo.Text = usuario.IsAdmin ? "Demandas de todos os setores" : "Demandas do setor";
            colSetor.Visible = usuario.IsAdmin;
            btnNovoFuncionario.Visible = usuario.IsAdmin;

            // Confere a inatividade a cada 5 segundos, inclusive com outra janela do programa aberta
            _timerSessao = new Timer(components) { Interval = 5000 };
            _timerSessao.Tick += timerSessao_Tick;
            _timerSessao.Start();
        }

        private readonly Timer _timerSessao;

        public bool PediuSaida { get; private set; }

        /// <summary>True quando a tela fechou porque a sessão expirou por inatividade.</summary>
        public bool SessaoExpirada { get; private set; }

        private void timerSessao_Tick(object sender, EventArgs e)
        {
            // Sem usuário logado também conta como expirada: ExigirUsuario encerra a sessão
            // ao detectar a inatividade, e a tela precisa voltar ao login mesmo assim
            if (SessionManager.UsuarioLogado != null && !SessionManager.Expirou)
            {
                return;
            }

            _timerSessao.Stop();

            // Fecha cadastros, demandas e mensagens abertos: dados não salvos são descartados
            List<Form> abertas = new List<Form>();
            foreach (Form tela in Application.OpenForms)
            {
                if (tela != this)
                {
                    abertas.Add(tela);
                }
            }
            for (int i = abertas.Count - 1; i >= 0; i--)
            {
                abertas[i].Close();
            }

            SessionManager.Encerrar();
            SessaoExpirada = true;
            PediuSaida = true;
            Close();
        }

        private void MainPageForm_Load(object sender, EventArgs e)
        {
            CarregarDemandas();
        }

        private void CarregarDemandas()
        {
            try
            {
                gridDemandas.AutoGenerateColumns = false;
                List<Demanda> demandas = ListarDemandas();
                gridDemandas.DataSource = demandas;
                lblContagem.Text = demandas.Count + (demandas.Count == 1 ? " demanda" : " demandas");
            }
            catch (Exception erro)
            {
                DialogHelper.MostrarErro(this, erro);
            }
        }

        /// <summary>Demandas do setor do usuário logado, ou de todos os setores para o administrador.</summary>
        private static List<Demanda> ListarDemandas()
        {
            Funcionario usuario = SessionManager.ExigirUsuario();

            const string sql = @"
                select d.id, d.setor_id, d.titulo, d.cliente, d.prazo, d.status, s.nome as setor_nome
                from demandas d
                join setores s on s.id = d.setor_id
                where d.excluido_em is null
                  and (d.setor_id = @setor_id or @is_admin = true)
                order by d.prazo, d.id";

            List<Demanda> demandas = new List<Demanda>();
            using (MySqlConnection conexao = ConnectionManager.Abrir())
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@setor_id", usuario.SetorId);
                comando.Parameters.AddWithValue("@is_admin", usuario.IsAdmin);

                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        demandas.Add(new Demanda
                        {
                            Id = leitor.GetInt32("id"),
                            SetorId = leitor.GetInt32("setor_id"),
                            SetorNome = leitor.GetString("setor_nome"),
                            Titulo = leitor.GetString("titulo"),
                            Cliente = leitor.GetString("cliente"),
                            Prazo = leitor.GetDateTime("prazo"),
                            Status = leitor.GetString("status")
                        });
                    }
                }
            }
            return demandas;
        }

        private void AbrirModal(int? demandaId)
        {
            using (DemandaModalForm modal = new DemandaModalForm(demandaId))
            {
                modal.ShowDialog(this);
            }

            // Se a sessão expirou com o modal aberto, a tela já está fechando
            if (!SessaoExpirada)
            {
                CarregarDemandas();
            }
        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            AbrirModal(null);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Demanda demanda = gridDemandas.CurrentRow == null ? null : gridDemandas.CurrentRow.DataBoundItem as Demanda;
            if (demanda == null)
            {
                DialogHelper.Informar(this, "Selecione uma demanda na tabela.");
                return;
            }
            AbrirModal(demanda.Id);
        }

        private void btnNovoFuncionario_Click(object sender, EventArgs e)
        {
            using (CadastroFuncionarioForm cadastro = new CadastroFuncionarioForm())
            {
                cadastro.ShowDialog(this);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarDemandas();
        }

        private void gridDemandas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colAcoes.Index)
            {
                Demanda demanda = gridDemandas.Rows[e.RowIndex].DataBoundItem as Demanda;
                if (demanda != null)
                {
                    AbrirModal(demanda.Id);
                }
            }
        }

        private void gridDemandas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Definido aqui porque o estilo de linha alternada sobrescreve o estilo da coluna
            if (e.ColumnIndex == colStatus.Index)
            {
                e.CellStyle.ForeColor = ThemeHelper.AzulCorporativo;
                e.CellStyle.SelectionForeColor = ThemeHelper.AzulCorporativo;
            }

            if (e.ColumnIndex == colPrazo.Index && e.Value is DateTime)
            {
                e.Value = ((DateTime)e.Value).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                e.FormattingApplied = true;
            }
        }

        private void gridDemandas_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Sem este tratamento, a tabela abre uma janela com os detalhes técnicos do erro
            e.ThrowException = false;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            SessionManager.Encerrar();
            PediuSaida = true;
            Close();
        }
    }
}
