namespace Application.DTO.Response
{
    public class ResponseOrcamentoMateriaisDTO
    {
        public int IdItemMaterial { get; set; }
        public int IdOrcamento { get; set; }
        public int IdItemServico { get; set; }
        public int IdMaterial { get; set; }
        public decimal Quantidade { get; set; }
        public decimal ValorUnitarioCobrado { get; set; }
        public decimal Subtotal { get; set; }
    }
}
