using Domain.Enums;

namespace Domain.Entities
{
    public class Clientes
    {
        public int IdCliente { get; private set; }
        public string NomeCompleto { get; private set; }
        public string TelefoneContato { get; private set; }
        public OrigemContatoEnum OrigemContato { get; private set; }

        public ICollection<EnderecosClientes> Enderecos { get; set; } = new List<EnderecosClientes>();
        public ICollection<Orcamentos> Orcamentos { get; set; } = new List<Orcamentos>();
        public ICollection<AgendaVisitas> AgendaVisitas { get; set; } = new List<AgendaVisitas>();

        public Clientes(string nomeCompleto, string telefoneContato, OrigemContatoEnum origemContato)
        {
            NomeCompleto = nomeCompleto;
            TelefoneContato = telefoneContato;
            OrigemContato = origemContato;
        }

        public void AtualizarNomeCompleto(string nomeCompleto)
        {
            if (nomeCompleto.Length < 3)
                throw new ArgumentException("O nome completo deve possuir no mínimo três caracteres");
            NomeCompleto = nomeCompleto;
        }

        public void AtualizarTelefoneContato(string telefoneContato)
        {
            if (telefoneContato.Length != 11)
                throw new ArgumentException("O nome completo deve possuir no mínimo três caracteres");
            TelefoneContato = telefoneContato;
        }
    }
}
