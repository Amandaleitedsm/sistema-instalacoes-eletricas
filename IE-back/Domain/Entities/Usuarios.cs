using Domain.Enums;

namespace Domain.Entities
{

    public class Usuarios
    {
        public int IdUsuario { get; private set; }
        public string Email { get; private set; } = null!;
        public string SenhaHash { get; private set; } = null!;
        public string Nome { get; private set; } = null!;
        public RoleEnum Role { get; private set; }  // Ex: Admin ou Eletricista

        private Usuarios() { }

        public Usuarios(string email, string senhaHash, string nome, RoleEnum role)
        {
            Email = email;
            SenhaHash = senhaHash;
            Nome = nome;
            Role = role;
        }

        public void AtualizarNome(string nome) => Nome = nome;
        public void AtualizarSenha(string senha) => SenhaHash = senha;
        public void AtualizarEmail(string email) => Email = email;
    }
}