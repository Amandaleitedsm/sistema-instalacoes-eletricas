using Domain.Enums;

namespace Application.DTO.Update
{
    public class AtualizarFaturamentoParcelasDTO
    {
        public DateTime? DataPagamento { get; set; }
        public StatusPagamentoParcelaEnum? StatusPagamento { get; set; }
    }
}