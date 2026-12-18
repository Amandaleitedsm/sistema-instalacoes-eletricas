namespace Application.DTO.Create
{
    public class CriarOrcamentoServicosDTO
    {
        public int IdOrcamento { get; set; }
        public int IdServico { get; set; }
        public int QuantidadeServico { get; set; }
        public int TempoEstimadoDias { get; set; }
        public int QuantidadeAjudantes { get; set; }
    }
}
