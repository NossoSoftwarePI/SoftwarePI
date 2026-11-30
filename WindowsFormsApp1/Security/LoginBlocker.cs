using System;

namespace WindowsFormsApp1.Security
{
    /// <summary>
    /// Conta as falhas consecutivas de login nesta tela e bloqueia por exatamente 1 minuto.
    /// O banco mantém um bloqueio igual por conta, para fechar o programa não burlar a regra.
    /// </summary>
    public class LoginBlocker
    {
        public const int LimiteTentativas = 5;
        public static readonly TimeSpan TempoBloqueio = TimeSpan.FromMinutes(1);

        private int _falhasConsecutivas;
        private DateTime? _bloqueadoAte;

        public bool EstaBloqueado
        {
            get { return _bloqueadoAte.HasValue && DateTime.UtcNow < _bloqueadoAte.Value; }
        }

        public TimeSpan TempoRestante
        {
            get { return EstaBloqueado ? _bloqueadoAte.Value - DateTime.UtcNow : TimeSpan.Zero; }
        }

        /// <summary>Conta uma falha e retorna true quando ela inicia o bloqueio.</summary>
        public bool RegistrarFalha()
        {
            _falhasConsecutivas++;
            if (_falhasConsecutivas < LimiteTentativas)
            {
                return false;
            }

            _falhasConsecutivas = 0;
            _bloqueadoAte = DateTime.UtcNow + TempoBloqueio;
            return true;
        }

        public void RegistrarSucesso()
        {
            _falhasConsecutivas = 0;
            _bloqueadoAte = null;
        }
    }
}
