using System;
using System.Windows.Forms;
using WindowsFormsApp1.Forms;
using WindowsFormsApp1.Security;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Sem isto, um erro não tratado abre a janela padrão do .NET, com o stack trace
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (origem, evento) => DialogHelper.MostrarErroInesperado(evento.Exception);
            AppDomain.CurrentDomain.UnhandledException += (origem, evento) => DialogHelper.MostrarErroFatal();

            // Qualquer tecla ou movimento do mouse no programa conta como atividade da sessão
            Application.AddMessageFilter(new FiltroAtividade());

            try
            {
                ExecutarTelas();
            }
            catch (Exception erro)
            {
                // Erros ao criar uma tela acontecem fora do laço de mensagens
                DialogHelper.MostrarErroInesperado(erro);
            }
        }

        private static void ExecutarTelas()
        {
            // Volta para o login sempre que o usuário clica em "Sair" ou a sessão expira
            bool sessaoExpirou = false;
            while (true)
            {
                using (LoginForm login = new LoginForm(sessaoExpirou))
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (MainPageForm principal = new MainPageForm())
                {
                    principal.ShowDialog();
                    if (!principal.PediuSaida)
                    {
                        return;
                    }
                    sessaoExpirou = principal.SessaoExpirada;
                }
            }
        }
    }
}
