using Domain.Enums;

namespace Domain.Entities
{
    public class FaturamentoParcelas
    {
        public int IdParcela { get; private set; }
        public int IdFaturamento { get; private set; }
        public int NumeroParcela { get; private set; }
        public decimal ValorParcela { get; private set; }
        public DateTime DataPagamento { get; private set; }
        public StatusPagamentoParcelaEnum StatusPagamento { get; private set; }

        public OrcamentoFaturamento Faturamento { get; private set; }

        public FaturamentoParcelas(
            int idFaturamento,
            int numeroParcela,
            decimal valorParcela,
            DateTime dataPagamento,
            StatusPagamentoParcelaEnum statusPagamento
        )
        {
            IdFaturamento = idFaturamento;
            NumeroParcela = numeroParcela;
            ValorParcela = valorParcela;
            DataPagamento = dataPagamento;
            StatusPagamento = statusPagamento;
        }

        public void AtualizarDataPagamento(DateTime data) => DataPagamento = data;

        public void AtualizarStatusPagamento(StatusPagamentoParcelaEnum statusPagamento) => StatusPagamento = statusPagamento;
    }
}
