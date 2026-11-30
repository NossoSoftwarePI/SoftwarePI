using System;
using System.Configuration;
using System.Diagnostics;
using System.Windows.Forms;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Security
{
    /// <summary>
    /// Mantém o funcionário logado, aplica a regra de isolamento de setores e encerra a sessão
    /// depois de um tempo sem uso, para um computador esquecido aberto não ficar logado.
    /// </summary>
    public static class SessionManager
    {
        private const int MinutosPadrao = 15;

        // Relógio monotônico: mudar a hora do Windows não prolonga nem encurta a sessão
        private static long _ultimaAtividade;

        public static Funcionario UsuarioLogado { get; private set; }

        /// <summary>15 minutos, ou o valor de SessaoMinutosInatividade no App.config (de 1 a 60).</summary>
        public static TimeSpan TempoLimiteInatividade
        {
            get
            {
                int minutos;
                string valor = ConfigurationManager.AppSettings["SessaoMinutosInatividade"];
                if (!int.TryParse(valor, out minutos) || minutos < 1 || minutos > 60)
                {
                    minutos = MinutosPadrao;
                }
                return TimeSpan.FromMinutes(minutos);
            }
        }

        public static TimeSpan TempoSemAtividade
        {
            get { return TimeSpan.FromSeconds((Stopwatch.GetTimestamp() - _ultimaAtividade) / (double)Stopwatch.Frequency); }
        }

        public static bool Expirou
        {
            get { return UsuarioLogado != null && TempoSemAtividade >= TempoLimiteInatividade; }
        }

        public static void Iniciar(Funcionario funcionario)
        {
            // Zera o relógio direto: RegistrarAtividade ignora sessões já expiradas
            _ultimaAtividade = Stopwatch.GetTimestamp();
            UsuarioLogado = funcionario;
        }

        public static void Encerrar()
        {
            UsuarioLogado = null;
        }

        public static void RegistrarAtividade()
        {
            // Depois de expirar, mexer no mouse não reabre a sessão: só um novo login
            if (Expirou)
            {
                return;
            }
            _ultimaAtividade = Stopwatch.GetTimestamp();
        }

        public static Funcionario ExigirUsuario()
        {
            if (UsuarioLogado == null)
            {
                throw new UnauthorizedAccessException("Acesso negado: nenhuma sessão ativa.");
            }
            if (Expirou)
            {
                Encerrar();
                throw new UnauthorizedAccessException("Sua sessão expirou por inatividade. Entre de novo.");
            }
            return UsuarioLogado;
        }

        public static void GarantirAcessoAoSetor(int setorId)
        {
            if (!ExigirUsuario().PodeAcessarSetor(setorId))
            {
                throw new UnauthorizedAccessException(
                    "Acesso negado: Você não tem permissão para alterar dados de outro setor.");
            }
        }
    }

    /// <summary>Conta teclado, clique, rolagem e movimento do mouse em qualquer tela do programa como atividade.</summary>
    public sealed class FiltroAtividade : IMessageFilter
    {
        private const int WmMouseMove = 0x0200;
        private const int WmLButtonDown = 0x0201;
        private const int WmRButtonDown = 0x0204;
        private const int WmMouseWheel = 0x020A;
        private const int WmKeyDown = 0x0100;
        private const int WmSysKeyDown = 0x0104;

        public bool PreFilterMessage(ref Message m)
        {
            switch (m.Msg)
            {
                case WmMouseMove:
                case WmLButtonDown:
                case WmRButtonDown:
                case WmMouseWheel:
                case WmKeyDown:
                case WmSysKeyDown:
                    SessionManager.RegistrarAtividade();
                    break;
            }
            return false;
        }
    }
}
