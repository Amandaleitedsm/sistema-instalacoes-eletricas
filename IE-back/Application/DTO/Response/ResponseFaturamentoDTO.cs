using Domain.Enums;

namespace Application.DTO.Response
{
    public class ResponseFaturamentoDTO
    {
        public int IdFaturamento { get; set; }
        public int IdOrcamento { get; set; }
        public TipoCobrancaEnum TipoCobranca { get; set; }
        public MetodoPagamentoEnum MetodoPagamento { get; set; }
        public decimal ValorTotalCobrado { get; set; }
        public decimal ValorTotalLiquido { get; set; }
        public StatusFaturamentoEnum StatusFaturamento { get; set; }
        public string? ObservacoesPagamento { get; set; }
    }
}
