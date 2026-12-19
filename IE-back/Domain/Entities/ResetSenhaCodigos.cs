using System;

namespace Domain.Entities
{
    public class ResetSenhaCodigos
    {
        public int IdReset { get; private set; }
        public int UsuarioId { get; private set; }
        public Usuarios Usuario { get; private set; } = null!;

        public string CodigoHash { get; private set; } = string.Empty;
        public DateTime Expiracao { get; private set; }
        public int TentativasRestantes { get; private set; }
        public bool Usado { get; private set; }
        public DateTime CriadoEm { get; private set; }

        private ResetSenhaCodigos() { }

        public ResetSenhaCodigos(int usuarioId, string codigoHash, int minutosValidade = 15, int maxTentativas = 5)
        {
            UsuarioId = usuarioId;
            CodigoHash = codigoHash;
            CriadoEm = DateTime.UtcNow;
            Expiracao = CriadoEm.AddMinutes(minutosValidade);
            TentativasRestantes = maxTentativas;
            Usado = false;
        }

        public bool EstaValido(DateTime agoraUtc) =>
            !Usado && agoraUtc <= Expiracao && TentativasRestantes > 0;

        public void RegistrarTentativaInvalida()
        {
            if (TentativasRestantes > 0)
                TentativasRestantes--;
        }

        public void MarcarComoUsado() => Usado = true;
    }
}