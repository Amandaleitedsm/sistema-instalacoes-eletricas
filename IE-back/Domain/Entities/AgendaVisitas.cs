using Domain.Enums;

namespace Domain.Entities
{
    public class AgendaVisitas
    {
        public int IdVisita { get; private set; }
        public int IdCliente { get; private set; }
        public int? IdOrcamento { get; private set; }
        public int IdEndereco { get; private set; }
        public TipoVisitaEnum TipoVisita { get; private set; }
        public DateTime DataAgendada { get; private set; }
        public string? ObservacoesVisita { get; private set; }

        public Clientes Cliente { get; private set; }
        public EnderecosClientes Enderecos {  get; private set; }
        public Orcamentos Orcamento { get; private set; }

        public AgendaVisitas(int idCliente, TipoVisitaEnum tipoVisita, DateTime dataAgendada, int idEndereco)
        {
            IdCliente = idCliente;
            TipoVisita = tipoVisita;
            IdEndereco = idEndereco;
            DataAgendada = dataAgendada;
        }

        public void AtualizarObservacoes(string observacoes) => ObservacoesVisita = observacoes;
        public void AtualizarDataAgendada(DateTime dataAgendada) => DataAgendada = dataAgendada;
        public void AdicionarIdOrcamento(int id) => IdOrcamento = id;
    }
}
