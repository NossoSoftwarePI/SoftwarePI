using System;
using System.Security.Cryptography;
using System.Text;

namespace WindowsFormsApp1.Security
{
    /// <summary>
    /// Hash de senha com PBKDF2-HMAC-SHA512 e salt aleatório por usuário, usado no login.
    /// PBKDF2 repete o cálculo milhares de vezes de propósito: um ataque de força bruta fica
    /// muito mais lento do que com um SHA-256 simples. O hash não pode ser revertido.
    /// </summary>
    public static class CryptoHelper
    {
        /// <summary>Valor recomendado pela OWASP para PBKDF2-HMAC-SHA512. Fica gravado por usuário, para poder subir no futuro.</summary>
        public const int Iteracoes = 220000;

        private const int TamanhoSalt = 16;
        private const int TamanhoHash = 32;

        public static string GerarSalt()
        {
            byte[] salt = new byte[TamanhoSalt];
            using (RandomNumberGenerator gerador = RandomNumberGenerator.Create())
            {
                gerador.GetBytes(salt);
            }
            return ParaHex(salt);
        }

        public static string GerarHashSenha(string senha, string saltHex, int iteracoes)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                Encoding.UTF8.GetBytes(senha), DeHex(saltHex), iteracoes, HashAlgorithmName.SHA512))
            {
                return ParaHex(pbkdf2.GetBytes(TamanhoHash));
            }
        }

        public static bool ConferirSenha(string senha, string saltHex, string hashSalvo, int iteracoes)
        {
            return IguaisEmTempoConstante(GerarHashSenha(senha, saltHex, iteracoes), hashSalvo);
        }

        /// <summary>Compara todos os caracteres, sem parar no primeiro diferente, evitando ataque por tempo de resposta.</summary>
        private static bool IguaisEmTempoConstante(string a, string b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int diferenca = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diferenca |= a[i] ^ b[i];
            }
            return diferenca == 0;
        }

        private static string ParaHex(byte[] bytes)
        {
            return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
        }

        private static byte[] DeHex(string hex)
        {
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }
    }
}
