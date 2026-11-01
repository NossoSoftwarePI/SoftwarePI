using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>Uma nota publicada no mural.</summary>
    public class Nota
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public string Autor { get; set; }
        public DateTime DataHora { get; set; }
        public bool Fixada { get; set; }
    }

    public partial class Form2 : Form
    {
        // ------------------------------------------------------------
        // Arrastar a janela pela barra do topo (o form não tem borda)
        // ------------------------------------------------------------
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        // ------------------------------------------------------------
        // Cores e fontes (mesma paleta do login)
        // ------------------------------------------------------------
        private static readonly Color CorPrincipal = Color.FromArgb(96, 121, 159);
        private static readonly Color CorTexto = Color.FromArgb(64, 64, 64);
        private static readonly Color CorSecundaria = Color.FromArgb(120, 120, 120);
        private static readonly Color CorLinha = Color.FromArgb(225, 225, 225);
        private static readonly Color CorFundoFixada = Color.FromArgb(238, 243, 251);

        private readonly Font _fTitulo = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font _fTexto = new Font("Segoe UI", 10F);
        private readonly Font _fMeta = new Font("Segoe UI", 8.5F);
        private readonly Font _fTag = new Font("Segoe UI", 8F, FontStyle.Bold);
        private readonly Font _fBotao = new Font("Segoe UI", 9F);
        private readonly Font _fVazio = new Font("Segoe UI", 11F);

        // ------------------------------------------------------------
        // Estado
        // ------------------------------------------------------------
        private readonly string _usuario;
        private readonly bool _isAdmin;
        private readonly Form _telaLogin;
        private readonly List<Nota> _notas = new List<Nota>();
        private int _proximoId = 1;

        // Fator de escala da tela (1.0 = 100%). Calculado no Load a partir da
        // largura do mural, para os cards criados por código acompanharem o DPI.
        private float _u = 1f;

        /// <summary>Construtor sem parâmetros: usado pelo Designer do Visual Studio.</summary>
        public Form2() : this("Usuário", false, null)
        {
        }

        /// <param name="usuario">Nome de quem fez login (aparece como autor das notas).</param>
        /// <param name="isAdmin">true = administrador (pode fixar/desafixar notas).</param>
        /// <param name="telaLogin">Form do login, para o botão "Sair" voltar a ele.</param>
        public Form2(string usuario, bool isAdmin, Form telaLogin)
        {
            InitializeComponent();

            _usuario = usuario;
            _isAdmin = isAdmin;
            _telaLogin = telaLogin;

            lblUsuario.Text = "Olá, " + _usuario + "   •   " + (_isAdmin ? "Administrador" : "Colaborador");

            FormClosed += delegate
            {
                _fTitulo.Dispose();
                _fTexto.Dispose();
                _fMeta.Dispose();
                _fTag.Dispose();
                _fBotao.Dispose();
                _fVazio.Dispose();
            };
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // 590 = largura do mural em pixels "lógicos" (100% de escala).
            _u = flowNotas.ClientSize.Width / 590f;

            CarregarExemplos();   // REMOVA esta linha quando houver banco de dados
            RenderizarNotas();
        }

        private int Px(int valor)
        {
            return (int)Math.Round(valor * _u);
        }

        // ============================================================
        // Eventos da tela
        // ============================================================

        private void Header_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Form1 login = _telaLogin as Form1;
            if (login == null)
            {
                Application.Exit();
                return;
            }

            login.LimparCampos();
            login.Show();
            Close();
        }

        // Faz a roda do mouse rolar o mural, a não ser que o usuário esteja digitando uma nota.
        private void flowNotas_MouseEnter(object sender, EventArgs e)
        {
            if (!pnlNovaNota.ContainsFocus)
            {
                flowNotas.Focus();
            }
        }

        private void btnPublicar_Click(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text.Trim();
            string texto = txtTexto.Text.Trim();

            if (titulo.Length == 0 || texto.Length == 0)
            {
                MessageBox.Show("Preencha o título e o texto da nota antes de publicar.",
                    "Nota incompleta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (titulo.Length > 80)
            {
                MessageBox.Show("O título pode ter no máximo 80 caracteres.",
                    "Título muito longo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AdicionarNota(titulo, texto, _usuario, DateTime.Now, false);

            txtTitulo.Text = string.Empty;
            txtTexto.Text = string.Empty;

            RenderizarNotas();
        }

        // ============================================================
        // Dados
        // ============================================================

        private void AdicionarNota(string titulo, string texto, string autor, DateTime dataHora, bool fixada)
        {
            _notas.Add(new Nota
            {
                Id = _proximoId++,
                Titulo = titulo,
                Texto = texto,
                Autor = autor,
                DataHora = dataHora,
                Fixada = fixada
            });
        }

        private void AlternarFixacao(int id)
        {
            if (!_isAdmin)
            {
                return; // só o administrador pode fixar/desafixar
            }

            Nota nota = _notas.FirstOrDefault(n => n.Id == id);
            if (nota == null)
            {
                return;
            }

            nota.Fixada = !nota.Fixada;
            RenderizarNotas();
            flowNotas.Focus();
        }

        // Notas de exemplo só para ver o visual do mural.
        private void CarregarExemplos()
        {
            AdicionarNota("Recesso de fim de ano",
                "O expediente será encerrado no dia 23/12 e retomado em 02/01. " +
                "Alinhem com suas equipes as entregas pendentes antes do recesso.",
                "Gerência", DateTime.Now.AddDays(-2), true);

            AdicionarNota("Reunião geral na sexta",
                "Pauta: resultados do trimestre e novas metas.\r\n" +
                "Sala 2, às 14h. Cheguem com 5 minutos de antecedência.",
                "Marina Souza", DateTime.Now.AddHours(-5), false);

            AdicionarNota("Manutenção do sistema",
                "O sistema ficará indisponível amanhã entre 12h e 13h para atualização. " +
                "Salvem seus trabalhos antes.",
                "Carlos Lima", DateTime.Now.AddMinutes(-40), false);
        }

        // ============================================================
        // Mural (cards criados por código)
        // ============================================================

        private void RenderizarNotas()
        {
            flowNotas.SuspendLayout();

            // Descarta os cards antigos
            for (int i = flowNotas.Controls.Count - 1; i >= 0; i--)
            {
                Control antigo = flowNotas.Controls[i];
                flowNotas.Controls.RemoveAt(i);
                antigo.Dispose();
            }

            // Reserva espaço da barra de rolagem para não aparecer rolagem horizontal
            int largura = flowNotas.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - Px(4);

            // Fixadas primeiro; dentro de cada grupo, as mais recentes no topo
            List<Nota> ordenadas = _notas
                .OrderByDescending(n => n.Fixada)
                .ThenByDescending(n => n.DataHora)
                .ToList();

            foreach (Nota nota in ordenadas)
            {
                flowNotas.Controls.Add(CriarCard(nota, largura));
            }

            if (ordenadas.Count == 0)
            {
                Label vazio = new Label();
                vazio.UseMnemonic = false;
                vazio.Text = "Nenhuma nota publicada ainda.\r\nEscreva a primeira no painel ao lado.";
                vazio.Font = _fVazio;
                vazio.ForeColor = CorSecundaria;
                vazio.BackColor = flowNotas.BackColor;
                vazio.Margin = new Padding(Px(4), Px(8), 0, 0);
                vazio.AutoSize = true;
                flowNotas.Controls.Add(vazio);
            }

            // Contador no topo do mural
            int total = _notas.Count;
            int fixadas = _notas.Count(n => n.Fixada);
            string contagem = total + (total == 1 ? " nota" : " notas");
            if (fixadas > 0)
            {
                contagem += "   •   " + fixadas + (fixadas == 1 ? " fixada" : " fixadas");
            }
            lblContagem.Text = contagem;

            flowNotas.ResumeLayout(true);
            flowNotas.AutoScrollPosition = new Point(0, 0);
        }

        private Control CriarCard(Nota nota, int largura)
        {
            int pad = Px(18);
            int larguraInterna = largura - 2 * pad;
            bool fixada = nota.Fixada;
            Color fundo = fixada ? CorFundoFixada : Color.White;

            Guna.UI2.WinForms.Guna2Panel card = new Guna.UI2.WinForms.Guna2Panel();
            card.BackColor = flowNotas.BackColor;   // cor "de fora" dos cantos arredondados
            card.FillColor = fundo;
            card.BorderRadius = Px(10);
            card.BorderThickness = fixada ? 2 : 1;
            card.BorderColor = fixada ? CorPrincipal : CorLinha;
            card.Margin = new Padding(0, 0, 0, Px(12));

            int y = pad;

            // Etiqueta "FIXADA"
            if (fixada)
            {
                Label tag = new Label();
                tag.UseMnemonic = false;
                tag.Text = "FIXADA";
                tag.Font = _fTag;
                tag.ForeColor = Color.White;
                tag.BackColor = CorPrincipal;
                tag.Padding = new Padding(Px(6), Px(2), Px(6), Px(2));
                tag.AutoSize = true;
                tag.Location = new Point(pad, y);
                card.Controls.Add(tag);
                y = tag.Bottom + Px(8);
            }

            // Título
            Label titulo = CriarLabel(nota.Titulo, _fTitulo, CorTexto, fundo, larguraInterna);
            titulo.Location = new Point(pad, y);
            card.Controls.Add(titulo);
            y = titulo.Bottom + Px(8);

            // Texto
            Label texto = CriarLabel(nota.Texto, _fTexto, CorTexto, fundo, larguraInterna);
            texto.Location = new Point(pad, y);
            card.Controls.Add(texto);
            y = texto.Bottom + Px(14);

            // Linha separadora
            Panel linha = new Panel();
            linha.BackColor = CorLinha;
            linha.Location = new Point(pad, y);
            linha.Size = new Size(larguraInterna, Math.Max(1, Px(1)));
            card.Controls.Add(linha);
            y = linha.Bottom + Px(12);

            // Rodapé: autor • data/hora  (e botão Fixar/Desafixar para o administrador)
            int larguraMeta = larguraInterna;
            Guna.UI2.WinForms.Guna2Button btnFixar = null;

            if (_isAdmin)
            {
                btnFixar = new Guna.UI2.WinForms.Guna2Button();
                btnFixar.Text = fixada ? "Desafixar" : "Fixar";
                btnFixar.Font = _fBotao;
                btnFixar.ForeColor = Color.White;
                btnFixar.BackColor = fundo;
                btnFixar.FillColor = fixada ? CorSecundaria : CorPrincipal;
                btnFixar.BorderRadius = Px(8);
                btnFixar.Cursor = Cursors.Hand;
                btnFixar.Size = new Size(Px(96), Px(32));

                int id = nota.Id;
                // BeginInvoke: o botão clicado é descartado ao redesenhar o mural,
                // então a ação roda depois que o evento de clique termina.
                btnFixar.Click += delegate
                {
                    BeginInvoke((MethodInvoker)delegate { AlternarFixacao(id); });
                };

                larguraMeta = larguraInterna - btnFixar.Width - Px(10);
            }

            string meta = nota.Autor + "   •   " +
                          nota.DataHora.ToString("dd/MM/yyyy 'às' HH:mm", CultureInfo.InvariantCulture);
            Label metaLabel = CriarLabel(meta, _fMeta, CorSecundaria, fundo, larguraMeta);

            int alturaRodape = metaLabel.Height;
            if (btnFixar != null)
            {
                alturaRodape = Math.Max(alturaRodape, btnFixar.Height);
                btnFixar.Location = new Point(largura - pad - btnFixar.Width, y);
                card.Controls.Add(btnFixar);
            }

            metaLabel.Location = new Point(pad, y + (alturaRodape - metaLabel.Height) / 2);
            card.Controls.Add(metaLabel);

            card.Size = new Size(largura, y + alturaRodape + pad);
            return card;
        }

        // Label que quebra linha sozinho e calcula a própria altura.
        private Label CriarLabel(string texto, Font fonte, Color cor, Color fundo, int larguraMaxima)
        {
            Label l = new Label();
            l.UseMnemonic = false;      // "&" aparece como "&", não como atalho
            l.Text = texto;
            l.Font = fonte;
            l.ForeColor = cor;
            l.BackColor = fundo;
            l.MaximumSize = new Size(larguraMaxima, 0);
            l.AutoSize = true;
            return l;
        }
    }
}
