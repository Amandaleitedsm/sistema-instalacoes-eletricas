using Domain.Enums;

namespace Application.DTO.Create
{
    public class CriarClientesDTO
    {
        public string NomeCompleto { get; set; }
        public string TelefoneContato { get; set; }
        public OrigemContatoEnum OrigemContato { get; set; }
    }
}
