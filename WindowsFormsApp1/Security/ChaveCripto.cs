using System;
using System.IO;
using System.Security.Cryptography;

namespace WindowsFormsApp1.Security
{
    /// <summary>
    /// Lê a chave de 256 bits do AES. Ela nunca fica no código nem no App.config: vem da variável
    /// de ambiente EXPEDITE_CHAVE_CRIPTO ou, se ela não existir, de um arquivo .env. O .env fica
    /// fora do Git (.gitignore). Este arquivo também é usado pela ferramenta ExpediteCripto.
    /// </summary>
    public static class ChaveCripto
    {
        public const string Variavel = "EXPEDITE_CHAVE_CRIPTO";
        public const int TamanhoChave = 32;

        // Procura o .env na pasta do programa e em até 5 pastas acima, até a raiz do repositório
        private const int NiveisDeBusca = 6;

        /// <summary>Quem chama deve apagar o vetor com Array.Clear depois de usar.</summary>
        public static byte[] Carregar()
        {
            string valor = Environment.GetEnvironmentVariable(Variavel);
            if (string.IsNullOrWhiteSpace(valor))
            {
                valor = LerDoArquivoEnv();
            }

            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new InvalidOperationException(
                    "A chave de criptografia não está configurada. Defina " + Variavel +
                    " na variável de ambiente ou no arquivo .env, como explica o README.");
            }

            byte[] chave;
            try
            {
                chave = Convert.FromBase64String(valor.Trim());
            }
            catch (FormatException)
            {
                chave = null;
            }

            if (chave == null || chave.Length != TamanhoChave)
            {
                // A mensagem nunca mostra o valor da chave
                throw new InvalidOperationException(
                    "A chave em " + Variavel + " não é válida. Gere uma nova com: ExpediteCripto gerar-chave");
            }
            return chave;
        }

        public static string GerarNova()
        {
            byte[] chave = new byte[TamanhoChave];
            using (RandomNumberGenerator gerador = RandomNumberGenerator.Create())
            {
                gerador.GetBytes(chave);
            }
            string texto = Convert.ToBase64String(chave);
            Array.Clear(chave, 0, chave.Length);
            return texto;
        }

        private static string LerDoArquivoEnv()
        {
            DirectoryInfo pasta = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            for (int nivel = 0; nivel < NiveisDeBusca && pasta != null; nivel++, pasta = pasta.Parent)
            {
                string caminho = Path.Combine(pasta.FullName, ".env");
                if (!File.Exists(caminho))
                {
                    continue;
                }

                foreach (string linha in File.ReadAllLines(caminho))
                {
                    string texto = linha.Trim();
                    if (texto.Length == 0 || texto.StartsWith("#"))
                    {
                        continue;
                    }

                    int igual = texto.IndexOf('=');
                    if (igual > 0 && texto.Substring(0, igual).Trim() == Variavel)
                    {
                        return texto.Substring(igual + 1).Trim().Trim('"');
                    }
                }
                return null;
            }
            return null;
        }
    }
}
