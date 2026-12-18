using Application.DTO.Response.Resumo;
using Domain.Enums;

namespace Application.DTO.Response
{
    public class ResponseCatalogoMateriaisDTO
    {
        public int IdMaterial { get; set; }
        public int IdCategoria { get; set; }
        public string DescricaoMaterial { get; set; }
        public UnidadeMedidaEnum UnidadeMedida { get; set; }
        public decimal PrecoUnitario { get; set; }
        public int? QuantidadeMinimaAtacado { get; set; }
        public decimal? PrecoAtacado { get; set; }
        public string? UrlFoto { get; set; }
        public ResponseResumoCategoriaMateriaisDTO Categoria { get; set; }
    }
}
