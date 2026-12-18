namespace Application.DTO.Response
{
    public class ResponseCustosAdicionaisDTO
    {
        public int IdCusto { get; set; }
        public int IdOrcamento { get; set; }
        public decimal? ValorTaxaAlimentacao { get; set; }
        public decimal? ValorFreteCalculado { get; set; }

    }
}
