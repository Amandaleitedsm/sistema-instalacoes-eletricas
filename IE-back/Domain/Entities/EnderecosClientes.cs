namespace Domain.Entities
{
    public class EnderecosClientes
    {
        public int IdEndereco { get; private set; }
        public int IdCliente { get; private set; }
        public string IdentificacaoLocal { get; private set; }
        public string Cep { get; private set; }
        public string Logradouro { get; private set; }
        public string Numero { get; private set; }
        public string? Complemento { get; private set; }
        public string Bairro { get; private set; }
        public string Cidade { get; private set; }
        public string Estado { get; private set; }

        public Clientes Cliente { get; private set; }

        public ICollection<Orcamentos> Orcamentos { get; set; } = new List<Orcamentos>();
        public ICollection<AgendaVisitas> AgendaVisitas { get; set; } = new List<AgendaVisitas>();

        public EnderecosClientes(
            int idCliente,
            string identificacaoLocal,
            string cep,
            string logradouro,
            string numero,
            string bairro,
            string cidade,
            string estado
        ) 
        {
            IdCliente = idCliente;
            IdentificacaoLocal = identificacaoLocal;
            Cep = cep;
            Logradouro = logradouro;
            Numero = numero;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
        }

        public void AtualizarComplemento(string complemento)
            => Complemento = complemento;
        public void AtualizarLogradouro(string logradouro)
            => Logradouro = logradouro;
        public void AtualizarCidade(string cidade)
            => Cidade = cidade;
        public void AtualizarEstado(string estado)
            => Estado = estado;
        public void AtualizarNumero(string numero)
            => Numero = numero;
        public void AtualizarBairro(string bairro)
            => Bairro = bairro;
        public void AdicionarComplemento(string complemento)
            => Complemento = complemento;
        public void AtualizarCep(string cep)
            => Cep = cep;
        public void AtualizarIdentificacaoLocal(string identificacaoLocal)
            => IdentificacaoLocal = identificacaoLocal;

    }
}
