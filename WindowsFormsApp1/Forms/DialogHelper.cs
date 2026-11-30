using System;
using System.Diagnostics;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp1.Forms
{
    /// <summary>Mensagens ao usuário com Guna2MessageDialog, sem expor stack trace nem detalhes internos.</summary>
    public static class DialogHelper
    {
        // Número do erro que o MySQL devolve quando uma trigger recusa a operação com signal
        private const int ErroDeTrigger = 1644;
        private const string MensagemInesperada = "Ocorreu um erro inesperado. Tente novamente.";

        public static void Informar(Form dono, string mensagem)
        {
            Mostrar(dono, mensagem, MessageDialogIcon.Information, MessageDialogButtons.OK);
        }

        public static bool Confirmar(Form dono, string mensagem)
        {
            return Mostrar(dono, mensagem, MessageDialogIcon.Warning, MessageDialogButtons.YesNo) == DialogResult.Yes;
        }

        /// <summary>Mostra a mensagem certa para cada tipo de erro esperado.</summary>
        public static void MostrarErro(Form dono, Exception erro)
        {
            string mensagem;
            MySqlException erroMySql = erro as MySqlException;

            if (erro is UnauthorizedAccessException || erro is ArgumentException || erro is InvalidOperationException)
            {
                mensagem = erro.Message;
            }
            else if (erroMySql != null && erroMySql.Number == ErroDeTrigger)
            {
                // Mensagens de trigger são escritas por nós, no script do banco
                mensagem = erroMySql.Message;
            }
            else if (erroMySql != null)
            {
                mensagem = "Não foi possível acessar o banco de dados. Tente novamente em instantes.";
            }
            else
            {
                mensagem = MensagemInesperada;
            }

            Mostrar(dono, mensagem, MessageDialogIcon.Error, MessageDialogButtons.OK);
        }

        /// <summary>Último recurso para erros não tratados: nunca mostra os detalhes da exceção.</summary>
        public static void MostrarErroInesperado(Exception erro)
        {
            Debug.WriteLine(erro);
            try
            {
                Mostrar(null, MensagemInesperada, MessageDialogIcon.Error, MessageDialogButtons.OK);
            }
            catch (Exception)
            {
                MostrarErroFatal();
            }
        }

        /// <summary>Versão sem Guna, para quando a própria interface falhou ou o erro veio de outra thread.</summary>
        public static void MostrarErroFatal()
        {
            MessageBox.Show(MensagemInesperada, "Expedite", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static DialogResult Mostrar(Form dono, string mensagem, MessageDialogIcon icone, MessageDialogButtons botoes)
        {
            using (Guna2MessageDialog dialogo = new Guna2MessageDialog())
            {
                dialogo.Parent = dono;
                dialogo.Caption = "Expedite";
                dialogo.Text = mensagem;
                dialogo.Icon = icone;
                dialogo.Buttons = botoes;
                dialogo.Style = MessageDialogStyle.Light;
                return dialogo.Show();
            }
        }
    }
}
