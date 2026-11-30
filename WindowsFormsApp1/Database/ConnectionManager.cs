using System;
using System.Configuration;
using MySql.Data.MySqlClient;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Database
{
    /// <summary>
    /// Gerencia a string de conexão e abre conexões com TLS obrigatório. Quem chama fecha a
    /// conexão com um bloco using. A senha fica fora do repositório, na variável de ambiente
    /// EXPEDITE_DB_SENHA, e nunca no código nem no App.config.
    /// </summary>
    public static class ConnectionManager
    {
        private const string VariavelSenha = "EXPEDITE_DB_SENHA";

        public static MySqlConnection Abrir()
        {
            string senha = Environment.GetEnvironmentVariable(VariavelSenha);
            if (string.IsNullOrEmpty(senha))
            {
                throw new InvalidOperationException(
                    "Defina a variável de ambiente " + VariavelSenha + " com a senha do banco e abra o programa de novo.");
            }

            MySqlConnectionStringBuilder dados = new MySqlConnectionStringBuilder
            {
                Server = ConfigurationManager.AppSettings["BancoServidor"],
                Port = uint.Parse(ConfigurationManager.AppSettings["BancoPorta"]),
                Database = ConfigurationManager.AppSettings["BancoNome"],
                UserID = ConfigurationManager.AppSettings["BancoUsuario"],
                Password = senha,
                SslMode = MySqlSslMode.Required
            };

            MySqlConnection conexao = new MySqlConnection(dados.ConnectionString);
            try
            {
                conexao.Open();
                return conexao;
            }
            catch
            {
                conexao.Dispose();
                throw;
            }
        }

        /// <summary>Grava um log. Com transação, ele só vale se a alteração também for confirmada.</summary>
        public static void RegistrarLog(MySqlConnection conexao, MySqlTransaction transacao, LogAuditoria log)
        {
            const string sql = @"
                insert into logs_auditoria (funcionario_id, demanda_id, acao, descricao)
                values (@funcionario_id, @demanda_id, @acao, @descricao)";

            using (MySqlCommand comando = new MySqlCommand(sql, conexao, transacao))
            {
                comando.Parameters.AddWithValue("@funcionario_id", log.FuncionarioId);
                comando.Parameters.AddWithValue("@demanda_id", log.DemandaId);
                comando.Parameters.AddWithValue("@acao", log.Acao);
                comando.Parameters.AddWithValue("@descricao", log.Descricao);
                comando.ExecuteNonQuery();
            }
        }
    }
}
