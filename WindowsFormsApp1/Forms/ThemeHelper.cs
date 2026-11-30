using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace WindowsFormsApp1.Forms
{
    /// <summary>Paleta Clean Corporate, aplicada a todos os controles de um formulário.</summary>
    public static class ThemeHelper
    {
        public static readonly Color Fundo = ColorTranslator.FromHtml("#F3F4F6");
        public static readonly Color Superficie = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color AzulCorporativo = ColorTranslator.FromHtml("#0056B3");
        public static readonly Color AzulClaro = ColorTranslator.FromHtml("#3B82F6");
        public static readonly Color AzulCabecalho = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color CinzaMedio = ColorTranslator.FromHtml("#D1D5DB");
        public static readonly Color LinhaAlternada = ColorTranslator.FromHtml("#F9FAFB");
        public static readonly Color Texto = ColorTranslator.FromHtml("#1F2937");
        public static readonly Color TextoSecundario = ColorTranslator.FromHtml("#6B7280");

        private const int Arredondamento = 6;

        // Marcadores usados na propriedade Tag dos controles
        public const string TagSuperficie = "superficie";
        public const string TagSecundario = "secundario";
        public const string TagDestaque = "destaque";

        public static void Aplicar(Form formulario)
        {
            formulario.BackColor = Fundo;
            formulario.ForeColor = Texto;
            AplicarFilhos(formulario, Fundo);
        }

        private static void AplicarFilhos(Control pai, Color fundoDoPai)
        {
            foreach (Control controle in pai.Controls)
            {
                Color fundoDosFilhos = fundoDoPai;

                if (controle is Guna2Panel)
                {
                    Guna2Panel painel = (Guna2Panel)controle;
                    bool superficie = TemTag(painel, TagSuperficie);
                    fundoDosFilhos = superficie ? Superficie : Fundo;
                    painel.BackColor = fundoDoPai;
                    painel.FillColor = fundoDosFilhos;
                    painel.BorderRadius = Arredondamento;
                    painel.ShadowDecoration.Enabled = superficie;
                    painel.ShadowDecoration.BorderRadius = Arredondamento;
                    painel.ShadowDecoration.Color = CinzaMedio;
                    painel.ShadowDecoration.Depth = 15;
                }
                else if (controle is Guna2TextBox) { AplicarTextBox((Guna2TextBox)controle, fundoDoPai); }
                else if (controle is Guna2Button) { AplicarBotao((Guna2Button)controle, fundoDoPai); }
                else if (controle is Guna2ComboBox) { AplicarCombo((Guna2ComboBox)controle, fundoDoPai); }
                else if (controle is Guna2DateTimePicker) { AplicarData((Guna2DateTimePicker)controle, fundoDoPai); }
                else if (controle is Guna2Chip) { AplicarChip((Guna2Chip)controle, fundoDoPai); }
                else if (controle is Guna2ControlBox) { AplicarControlBox((Guna2ControlBox)controle, fundoDoPai); }
                else if (controle is Guna2DataGridView) { AplicarTabela((Guna2DataGridView)controle); }
                else if (controle is Label)
                {
                    controle.BackColor = Color.Transparent;
                    controle.ForeColor = TemTag(controle, TagSecundario) ? TextoSecundario
                        : TemTag(controle, TagDestaque) ? AzulCorporativo : Texto;
                }

                AplicarFilhos(controle, fundoDosFilhos);
            }
        }

        /// <summary>Converte uma medida de 100% de escala para o DPI atual da tela.</summary>
        private static int Escalar(Control controle, int medida)
        {
            using (Graphics tela = controle.CreateGraphics())
            {
                return (int)(medida * tela.DpiY / 96f);
            }
        }

        private static bool TemTag(Control controle, string tag)
        {
            return tag.Equals(controle.Tag as string);
        }

        private static void AplicarTextBox(Guna2TextBox campo, Color fundoDoPai)
        {
            campo.BackColor = fundoDoPai;
            campo.FillColor = Superficie;
            campo.ForeColor = Texto;
            campo.BorderColor = CinzaMedio;
            campo.BorderRadius = Arredondamento;
            campo.PlaceholderForeColor = TextoSecundario;
            campo.FocusedState.BorderColor = AzulClaro;
            campo.HoverState.BorderColor = AzulClaro;
            campo.DisabledState.FillColor = Fundo;
            campo.DisabledState.ForeColor = TextoSecundario;
            campo.DisabledState.BorderColor = CinzaMedio;
            campo.DisabledState.PlaceholderForeColor = TextoSecundario;
        }

        private static void AplicarBotao(Guna2Button botao, Color fundoDoPai)
        {
            bool secundario = TemTag(botao, TagSecundario);
            botao.BackColor = fundoDoPai;
            botao.BorderRadius = Arredondamento;
            botao.FillColor = secundario ? Superficie : AzulCorporativo;
            botao.ForeColor = secundario ? Texto : Superficie;
            botao.BorderThickness = secundario ? 1 : 0;
            botao.BorderColor = CinzaMedio;
            botao.HoverState.FillColor = secundario ? LinhaAlternada : AzulCabecalho;
            botao.HoverState.ForeColor = secundario ? Texto : Superficie;
            botao.HoverState.BorderColor = AzulClaro;
            botao.PressedColor = AzulClaro;
            botao.DisabledState.FillColor = CinzaMedio;
            botao.DisabledState.ForeColor = TextoSecundario;
            botao.DisabledState.BorderColor = CinzaMedio;
        }

        private static void AplicarCombo(Guna2ComboBox combo, Color fundoDoPai)
        {
            combo.BackColor = fundoDoPai;
            combo.ItemHeight = Escalar(combo, 34);
            combo.BorderRadius = Arredondamento;
            combo.FillColor = Superficie;
            combo.ForeColor = Texto;
            combo.BorderColor = CinzaMedio;
            combo.FocusedColor = AzulClaro;
            combo.FocusedState.BorderColor = AzulClaro;
            combo.HoverState.BorderColor = AzulClaro;
            combo.HoverState.FillColor = Superficie;
            combo.HoverState.ForeColor = Texto;
            combo.DisabledState.FillColor = Fundo;
            combo.DisabledState.ForeColor = TextoSecundario;
            combo.DisabledState.BorderColor = CinzaMedio;
            combo.ItemsAppearance.BackColor = Superficie;
            combo.ItemsAppearance.ForeColor = Texto;
            combo.ItemsAppearance.SelectedBackColor = AzulClaro;
            combo.ItemsAppearance.SelectedForeColor = Superficie;
        }

        private static void AplicarData(Guna2DateTimePicker data, Color fundoDoPai)
        {
            data.BackColor = fundoDoPai;
            data.BorderRadius = Arredondamento;
            data.FillColor = Superficie;
            data.ForeColor = Texto;
            data.BorderColor = CinzaMedio;
            data.BorderThickness = 1;
            data.FocusedColor = AzulClaro;
            data.HoverState.BorderColor = AzulClaro;
            data.HoverState.FillColor = Superficie;
            data.HoverState.ForeColor = Texto;
            data.CheckedState.BorderColor = AzulClaro;
            data.CheckedState.FillColor = Superficie;
            data.CheckedState.ForeColor = Texto;
        }

        private static void AplicarChip(Guna2Chip chip, Color fundoDoPai)
        {
            chip.BackColor = fundoDoPai;
            chip.FillColor = AzulCabecalho;
            chip.BorderColor = AzulCabecalho;
            chip.BorderThickness = 1;
            chip.ForeColor = Superficie;
            chip.IsClosable = false;
        }

        private static void AplicarControlBox(Guna2ControlBox caixa, Color fundoDoPai)
        {
            caixa.BackColor = fundoDoPai;
            caixa.FillColor = fundoDoPai;
            caixa.IconColor = TextoSecundario;
            caixa.HoverState.FillColor = CinzaMedio;
            caixa.HoverState.IconColor = Texto;
        }

        private static void AplicarTabela(Guna2DataGridView tabela)
        {
            Font fonte = new Font("Segoe UI", 9.75F);
            Font fonteCabecalho = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            tabela.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Default;
            tabela.ThemeStyle.BackColor = Superficie;
            tabela.ThemeStyle.GridColor = CinzaMedio;
            tabela.ThemeStyle.ReadOnly = true;
            tabela.ThemeStyle.HeaderStyle.BackColor = AzulCabecalho;
            tabela.ThemeStyle.HeaderStyle.ForeColor = Superficie;
            tabela.ThemeStyle.HeaderStyle.Font = fonteCabecalho;
            tabela.ThemeStyle.HeaderStyle.Height = Escalar(tabela, 40);
            tabela.ThemeStyle.RowsStyle.Height = Escalar(tabela, 38);
            tabela.ColumnHeadersHeight = Escalar(tabela, 40);
            tabela.RowTemplate.Height = Escalar(tabela, 38);
            tabela.ThemeStyle.RowsStyle.BackColor = Superficie;
            tabela.ThemeStyle.RowsStyle.ForeColor = Texto;
            tabela.ThemeStyle.RowsStyle.SelectionBackColor = CinzaMedio;
            tabela.ThemeStyle.RowsStyle.SelectionForeColor = Texto;
            tabela.ThemeStyle.RowsStyle.Font = fonte;
            tabela.ThemeStyle.AlternatingRowsStyle.BackColor = LinhaAlternada;
            tabela.ThemeStyle.AlternatingRowsStyle.ForeColor = Texto;
            tabela.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = CinzaMedio;
            tabela.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Texto;
            tabela.ThemeStyle.AlternatingRowsStyle.Font = fonte;

            tabela.BackgroundColor = Superficie;
            tabela.GridColor = CinzaMedio;
            tabela.EnableHeadersVisualStyles = false;
            tabela.ColumnHeadersDefaultCellStyle.BackColor = AzulCabecalho;
            tabela.ColumnHeadersDefaultCellStyle.ForeColor = Superficie;
            tabela.ColumnHeadersDefaultCellStyle.SelectionBackColor = AzulCabecalho;
            tabela.ColumnHeadersDefaultCellStyle.SelectionForeColor = Superficie;
            tabela.ColumnHeadersDefaultCellStyle.Font = fonteCabecalho;
            tabela.DefaultCellStyle.BackColor = Superficie;
            tabela.DefaultCellStyle.ForeColor = Texto;
            tabela.DefaultCellStyle.SelectionBackColor = CinzaMedio;
            tabela.DefaultCellStyle.SelectionForeColor = Texto;
            tabela.DefaultCellStyle.Font = fonte;
            tabela.AlternatingRowsDefaultCellStyle.BackColor = LinhaAlternada;
            tabela.AlternatingRowsDefaultCellStyle.ForeColor = Texto;
            tabela.AlternatingRowsDefaultCellStyle.SelectionBackColor = CinzaMedio;
            tabela.AlternatingRowsDefaultCellStyle.SelectionForeColor = Texto;
            tabela.AlternatingRowsDefaultCellStyle.Font = fonte;
        }
    }
}
