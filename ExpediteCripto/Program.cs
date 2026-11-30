using System;
using System.Security.Cryptography;
using System.Text;
using WindowsFormsApp1.Security;

namespace ExpediteCripto
{
    /// <summary>
    /// Ferramenta da demonstração. A DESCRIPTOGRAFIA da senha só é usada aqui: o aplicativo cifra,
    /// mas nenhuma tela decifra. CryptoService.Decifrar é compilado nos dois projetos, porque eles
    /// compartilham o mesmo arquivo. Ela lê a mesma chave do aplicativo (variável de ambiente ou .env).
    /// </summary>
    internal static class Program
    {
        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                string comando = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;

                if (comando == "gerar-chave" && args.Length == 1)
                {
                    Console.WriteLine("Nova chave AES-256 (32 bytes aleatórios, em Base64). Guarde-a fora do Git:");
                    Console.WriteLine();
                    Console.WriteLine(ChaveCripto.Variavel + "=" + ChaveCripto.GerarNova());
                    return 0;
                }

                if (comando == "decifrar" && args.Length == 3)
                {
                    string senha = CryptoService.Decifrar(args[1], CryptoService.ContextoSenha(args[2]));
                    Console.WriteLine("Senha original de " + args[2] + ":");
                    Console.WriteLine(senha);
                    return 0;
                }

                if (comando == "cifrar" && args.Length == 3)
                {
                    Console.WriteLine(CryptoService.Cifrar(args[1], CryptoService.ContextoSenha(args[2])));
                    return 0;
                }

                MostrarAjuda();
                return 2;
            }
            catch (Exception erro) when (erro is CryptographicException || erro is InvalidOperationException)
            {
                Console.Error.WriteLine("Erro: " + erro.Message);
                return 1;
            }
        }

        private static void MostrarAjuda()
        {
            Console.WriteLine("Uso:");
            Console.WriteLine("  ExpediteCripto gerar-chave");
            Console.WriteLine("  ExpediteCripto decifrar \"<valor de senha_cifrada>\" <e-mail do funcionário>");
            Console.WriteLine("  ExpediteCripto cifrar \"<texto>\" <e-mail do funcionário>");
            Console.WriteLine();
            Console.WriteLine("A chave vem de " + ChaveCripto.Variavel + " (variável de ambiente ou arquivo .env).");
            Console.WriteLine("O e-mail é obrigatório porque faz parte da autenticação do AES-GCM.");
        }
    }
}
