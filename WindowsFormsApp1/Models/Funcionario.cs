namespace WindowsFormsApp1.Models
{
    /// <summary>Usuário logado. O hash da senha fica fora desta classe de propósito.</summary>
    public class Funcionario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Cargo { get; set; }
        public int SetorId { get; set; }
        public string SetorNome { get; set; }

        public virtual bool IsAdmin
        {
            get { return false; }
        }

        /// <summary>Funcionário comum só acessa o próprio setor.</summary>
        public virtual bool PodeAcessarSetor(int setorId)
        {
            return setorId == SetorId;
        }
    }

    /// <summary>Herda de Funcionario e amplia a regra de acesso (polimorfismo).</summary>
    public class Administrador : Funcionario
    {
        public override bool IsAdmin
        {
            get { return true; }
        }

        public override bool PodeAcessarSetor(int setorId)
        {
            return true;
        }
    }
}
