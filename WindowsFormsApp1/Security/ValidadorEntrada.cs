using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace WindowsFormsApp1.Security
{
    /// <summary>Regras de entrada compartilhadas pelo login e pelo cadastro. Os limites seguem as colunas do banco.</summary>
    public static class ValidadorEntrada
    {
        public const int TamanhoMaximoEmail = 150;
        public const int TamanhoMaximoNome = 120;
        public const int TamanhoMaximoCargo = 80;
        public const int TamanhoMinimoSenha = 8;
        public const int TamanhoMaximoSenha = 64;

        /// <summary>Tempo máximo de cada regex: um texto malicioso não consegue travar a tela.</summary>
        public static readonly TimeSpan LimiteRegex = TimeSpan.FromMilliseconds(250);

        private static readonly Regex FormatoEmail = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant, LimiteRegex);

        public static bool EmailValido(string email)
        {
            return !string.IsNullOrEmpty(email)
                && email.Length <= TamanhoMaximoEmail
                && CombinaComFormato(FormatoEmail, email);
        }

        /// <summary>Recusa o texto se a regex passar do tempo limite, em vez de gerar erro.</summary>
        public static bool CombinaComFormato(Regex formato, string texto)
        {
            try
            {
                return formato.IsMatch(texto);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        /// <summary>Retorna null se a senha for aceita, ou o motivo da recusa.</summary>
        public static string ValidarNovaSenha(string senha)
        {
            if (senha == null || senha.Length < TamanhoMinimoSenha || senha.Length > TamanhoMaximoSenha)
            {
                return "A senha precisa ter de " + TamanhoMinimoSenha + " a " + TamanhoMaximoSenha + " caracteres.";
            }
            if (!senha.Any(char.IsLetter) || !senha.Any(char.IsDigit))
            {
                return "A senha precisa ter letras e números.";
            }
            if (senha.Trim().Length != senha.Length)
            {
                return "A senha não pode começar nem terminar com espaço.";
            }
            return null;
        }

        /// <summary>Recusa texto vazio, longo demais ou com caracteres de controle.</summary>
        public static bool TextoValido(string texto, int tamanhoMaximo)
        {
            return !string.IsNullOrWhiteSpace(texto)
                && texto.Length <= tamanhoMaximo
                && !texto.Any(char.IsControl);
        }
    }
}
