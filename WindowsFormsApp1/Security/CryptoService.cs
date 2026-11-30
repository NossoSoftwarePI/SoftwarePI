using System;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace WindowsFormsApp1.Security
{
    /// <summary>
    /// Criptografia simétrica autenticada com AES-256-GCM, que é reversível com a chave certa.
    /// O .NET Framework 4.7.2 não tem AES-GCM nativo, por isso a implementação é a da BouncyCastle.
    ///
    /// Formato gravado no banco: "v1." + Base64(nonce de 12 bytes + texto cifrado + tag de 16 bytes).
    /// - O nonce é aleatório: a mesma senha cifrada duas vezes gera valores diferentes.
    /// - A tag autentica o valor: qualquer byte alterado no banco faz a decifragem falhar.
    /// - O contexto (dados associados) amarra o valor a uma linha: copiar a senha cifrada de um
    ///   funcionário para outro também faz a decifragem falhar.
    /// </summary>
    public static class CryptoService
    {
        private const string Versao = "v1.";
        private const int TamanhoNonce = 12;
        private const int TamanhoTagBits = 128;

        /// <summary>Contexto usado para a senha de um funcionário: amarra o valor cifrado ao e-mail dele.</summary>
        public static string ContextoSenha(string email)
        {
            return "expedite.funcionarios.senha:" + email.Trim().ToLowerInvariant();
        }

        public static string Cifrar(string textoPlano, string contexto)
        {
            byte[] chave = ChaveCripto.Carregar();
            byte[] dados = Encoding.UTF8.GetBytes(textoPlano);
            try
            {
                byte[] nonce = new byte[TamanhoNonce];
                using (RandomNumberGenerator gerador = RandomNumberGenerator.Create())
                {
                    gerador.GetBytes(nonce);
                }

                GcmBlockCipher aes = new GcmBlockCipher(new AesEngine());
                aes.Init(true, new AeadParameters(new KeyParameter(chave), TamanhoTagBits, nonce, Encoding.UTF8.GetBytes(contexto)));

                byte[] cifrado = new byte[aes.GetOutputSize(dados.Length)];
                int tamanho = aes.ProcessBytes(dados, 0, dados.Length, cifrado, 0);
                aes.DoFinal(cifrado, tamanho);

                byte[] resultado = new byte[nonce.Length + cifrado.Length];
                Buffer.BlockCopy(nonce, 0, resultado, 0, nonce.Length);
                Buffer.BlockCopy(cifrado, 0, resultado, nonce.Length, cifrado.Length);
                return Versao + Convert.ToBase64String(resultado);
            }
            finally
            {
                Array.Clear(chave, 0, chave.Length);
                Array.Clear(dados, 0, dados.Length);
            }
        }

        public static string Decifrar(string valorGravado, string contexto)
        {
            byte[] pacote = LerPacote(valorGravado);
            byte[] chave = ChaveCripto.Carregar();
            try
            {
                byte[] nonce = new byte[TamanhoNonce];
                Buffer.BlockCopy(pacote, 0, nonce, 0, TamanhoNonce);

                GcmBlockCipher aes = new GcmBlockCipher(new AesEngine());
                aes.Init(false, new AeadParameters(new KeyParameter(chave), TamanhoTagBits, nonce, Encoding.UTF8.GetBytes(contexto)));

                byte[] aberto = new byte[aes.GetOutputSize(pacote.Length - TamanhoNonce)];
                int tamanho = aes.ProcessBytes(pacote, TamanhoNonce, pacote.Length - TamanhoNonce, aberto, 0);
                tamanho += aes.DoFinal(aberto, tamanho);
                string texto = Encoding.UTF8.GetString(aberto, 0, tamanho);
                Array.Clear(aberto, 0, aberto.Length);
                return texto;
            }
            catch (InvalidCipherTextException)
            {
                // A tag não confere: chave errada, contexto errado ou valor adulterado
                throw new CryptographicException(
                    "Não foi possível decifrar: a chave, o e-mail ou o valor não conferem, ou o valor foi alterado.");
            }
            finally
            {
                Array.Clear(chave, 0, chave.Length);
            }
        }

        private static byte[] LerPacote(string valorGravado)
        {
            if (string.IsNullOrWhiteSpace(valorGravado) || !valorGravado.StartsWith(Versao, StringComparison.Ordinal))
            {
                throw new CryptographicException("O valor não está no formato v1 do Expedite.");
            }

            byte[] pacote;
            try
            {
                pacote = Convert.FromBase64String(valorGravado.Substring(Versao.Length).Trim());
            }
            catch (FormatException)
            {
                throw new CryptographicException("O valor não está no formato v1 do Expedite.");
            }

            if (pacote.Length < TamanhoNonce + TamanhoTagBits / 8)
            {
                throw new CryptographicException("O valor está incompleto.");
            }
            return pacote;
        }
    }
}
