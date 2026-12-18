using Domain.Enums;

namespace Application.DTO.Response
{
    public class ResponseClientesDTO
    {
        public int IdCliente { get; set; }
        public string NomeCompleto { get; set; }
        public string TelefoneContato { get; set; }
        public OrigemContatoEnum OrigemContato { get; set; }

        public IEnumerable<ResponseEnderecosClientesDTO>? Enderecos { get; set; }
        public IEnumerable<ResponseOrcamentosDTO>? Orcamentos { get; set; }
        public IEnumerable<ResponseAgendaVisitasDTO>? AgendaVisitas { get; set; }
    }
}
