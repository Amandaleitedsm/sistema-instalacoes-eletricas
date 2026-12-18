using Domain.Enums;

namespace Application.DTO.Response.Resumo
{
    public class ResponseResumoClientesDTO
    {
        public int IdCliente { get; set; }
        public string NomeCompleto { get; set; }
        public string TelefoneContato { get; set; }
        public OrigemContatoEnum OrigemContato { get; set; }
    }
}
