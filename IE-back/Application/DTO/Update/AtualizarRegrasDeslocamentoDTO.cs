namespace Application.DTO.Update
{
    public class AtualizarRegrasDeslocamentoDTO
    {
        public string? NomeRegra { get; set; }
        public int? FranquiaKmIsento { get; set; }
        public int? FranquiaKmBase { get; set; }
        public decimal? ValorTaxaBase { get; set; }
        public decimal? ValorKmAdicional { get; set; }
        public bool? CobrarIdaEVolta { get; set; }
    }
}
