using Domain.Enums;

namespace Application.DTO.Create
{
    public class CriarAgendaVisitasDTO
    {
        public int IdCliente { get; set; }
        public int? IdOrcamento { get; set; }
        public int IdEndereco { get; set; }
        public TipoVisitaEnum TipoVisita { get; set; }
        public DateTime DataAgendada { get; set; }
        public string? ObservacoesVisita { get; set; }
    }
}
