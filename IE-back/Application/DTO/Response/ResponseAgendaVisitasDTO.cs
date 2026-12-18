using Domain.Enums;

namespace Application.DTO.Response
{
    public class ResponseAgendaVisitasDTO
    {
        public int IdVisita { get; set; }
        public int IdCliente { get; set; }
        public int? IdOrcamento { get; set; }
        public TipoVisitaEnum TipoVisita { get; set; }
        public DateTime DataAgendada { get; set; }
        public string? ObservacoesVisita { get; set; }
    }
}
