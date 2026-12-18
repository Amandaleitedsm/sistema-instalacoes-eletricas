using Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Application.DTO.Create
{
    public class CriarCatalogoMateriaisDTO
    {
        public int IdCategoria { get; set; }
        public string DescricaoMaterial { get; set; }
        public UnidadeMedidaEnum UnidadeMedida { get; set; }
        public decimal PrecoUnitario { get; set; }
        public int? QuantidadeMinimaAtacado { get; set; }
        public decimal? PrecoAtacado { get; set; }
        public IFormFile? UrlFoto { get; set; }
    }
}
