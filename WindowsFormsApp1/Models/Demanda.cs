using System;
using System.Linq;
using System.Net.Mail;

namespace WindowsFormsApp1.Models
{
    public class Demanda
    {
        public const string StatusNaFila = "Na Fila";
        public const string StatusEmProgresso = "Em Progresso";
        public const string StatusConcluida = "Concluída";

        public int Id { get; set; }
        public int SetorId { get; set; }
        public string SetorNome { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Cliente { get; set; }
        public string EmailCliente { get; set; }
        public string TelefoneCliente { get; set; }
        public decimal Orcamento { get; set; }
        public DateTime Prazo { get; set; }
        public string Status { get; set; } = StatusNaFila;

        /// <summary>Texto da coluna "Ações" da tabela.</summary>
        public string Acao
        {
            get { return "Abrir"; }
        }

        /// <summary>Valida as entradas e normaliza o telefone para só dígitos.</summary>
        public void Validar()
        {
            Titulo = (Titulo ?? string.Empty).Trim();
            Cliente = (Cliente ?? string.Empty).Trim();
            EmailCliente = (EmailCliente ?? string.Empty).Trim();
            TelefoneCliente = new string((TelefoneCliente ?? string.Empty).Where(char.IsDigit).ToArray());
            Descricao = string.IsNullOrWhiteSpace(Descricao) ? null : Descricao.Trim();

            if (Titulo.Length == 0 || Titulo.Length > 150)
            {
                throw new ArgumentException("Informe o assunto, com até 150 caracteres.");
            }
            if (Descricao != null && Descricao.Length > 5000)
            {
                throw new ArgumentException("A descrição pode ter até 5000 caracteres.");
            }
            if (Cliente.Length == 0 || Cliente.Length > 120)
            {
                throw new ArgumentException("Informe o nome do cliente, com até 120 caracteres.");
            }
            if (EmailCliente.Length > 150 || !EmailValido(EmailCliente))
            {
                throw new ArgumentException("Informe um e-mail válido para o cliente.");
            }
            if (TelefoneCliente.Length < 10 || TelefoneCliente.Length > 13)
            {
                throw new ArgumentException("Informe o telefone do cliente com DDD.");
            }
            if (Orcamento < 0 || Orcamento > 9999999999.99m)
            {
                throw new ArgumentException("Informe um orçamento válido.");
            }
            if (Status != StatusNaFila && Status != StatusEmProgresso && Status != StatusConcluida)
            {
                throw new ArgumentException("Status inválido.");
            }
        }

        private static bool EmailValido(string email)
        {
            try
            {
                MailAddress endereco = new MailAddress(email);
                return endereco.Address == email && endereco.Host.Contains(".");
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
