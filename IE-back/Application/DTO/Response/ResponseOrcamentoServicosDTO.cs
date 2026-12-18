namespace Application.DTO.Response
{
    public class ResponseOrcamentoServicosDTO
    {
        public int IdItemServico { get; set; }
        public int IdOrcamento { get; set; }
        public int IdServico { get; set; }
        public int QuantidadeServico { get; set; }
        public decimal TempoEstimadoDias { get; set; }
        public decimal ValorProfissionalCobrado { get; set; }
        public int QuantidadeAjudantes { get; set; }
        public decimal ValorAjudanteCobrado { get; set; }
        public decimal Subtotal { get; set; }
    }
}
