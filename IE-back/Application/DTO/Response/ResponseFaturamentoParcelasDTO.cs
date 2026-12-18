using Domain.Enums;

namespace Application.DTO.Response
{
    public class ResponseFaturamentoParcelasDTO
    {
        public int IdParcela { get; set; }
        public int IdFaturamento { get; set; }
        public int NumeroParcela { get; set; }
        public decimal ValorParcela { get; set; }
        public DateTime DataPagamento { get; set; }
        public StatusPagamentoParcelaEnum StatusPagamento { get; set; }
    }
}
