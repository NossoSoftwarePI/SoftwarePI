namespace WindowsFormsApp1.Models
{
    /// <summary>Uma linha da tabela logs_auditoria. A data e a hora são gravadas pelo banco.</summary>
    public class LogAuditoria
    {
        public const string LoginOk = "login_ok";
        public const string LoginFalha = "login_falha";
        public const string CriarDemanda = "criar_demanda";
        public const string EditarDemanda = "editar_demanda";
        public const string AlterarStatus = "alterar_status";
        public const string ExcluirDemanda = "excluir_demanda";
        public const string CriarFuncionario = "criar_funcionario";

        private const int TamanhoMaximoDescricao = 255;

        private string _descricao;

        public int? FuncionarioId { get; set; }
        public int? DemandaId { get; set; }
        public string Acao { get; set; }

        public string Descricao
        {
            get { return _descricao; }
            set
            {
                _descricao = value != null && value.Length > TamanhoMaximoDescricao
                    ? value.Substring(0, TamanhoMaximoDescricao)
                    : value;
            }
        }
    }
}
