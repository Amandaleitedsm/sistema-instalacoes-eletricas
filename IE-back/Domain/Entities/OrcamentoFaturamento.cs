using Domain.Enums;

namespace Domain.Entities
{
    public class OrcamentoFaturamento
    {
        public int IdFaturamento { get; private set; }
        public int IdOrcamento { get; private set; }
        public TipoCobrancaEnum TipoCobranca { get; private set; }
        public MetodoPagamentoEnum MetodoPagamento { get; private set; }
        public decimal ValorTotalCobrado { get; private set; }
        public decimal ValorTotalLiquido { get; private set; }
        public StatusFaturamentoEnum StatusFaturamento { get; private set; }
        public string? ObservacoesPagamento { get; private set; }

        public Orcamentos Orcamento { get; private set; }
        public ICollection<FaturamentoParcelas> Parcelas { get; private set; }

        public OrcamentoFaturamento(
            int idOrcamento,
            TipoCobrancaEnum tipoCobranca,
            MetodoPagamentoEnum metodoPagamento,
            decimal valorTotalCobrado,
            decimal valorTotalLiquido,
            StatusFaturamentoEnum statusFaturamento
        )
        {
            IdOrcamento = idOrcamento;
            TipoCobranca = tipoCobranca;
            MetodoPagamento = metodoPagamento;
            ValorTotalCobrado = valorTotalCobrado;
            ValorTotalLiquido = valorTotalLiquido;
            StatusFaturamento = statusFaturamento;
        }

        public void AtualizarObservacoes(string observacoes) 
            => ObservacoesPagamento = observacoes;
        public void AtualizarTipoCobranca(TipoCobrancaEnum tipo) 
            => TipoCobranca = tipo;
        public void AtualizarMetodoPagamento(MetodoPagamentoEnum metodo) 
            => MetodoPagamento = metodo;
        public void AtualizarValorLiquido(decimal valor) 
            => ValorTotalLiquido = valor;
        public void AtualizarValorCobrado(decimal valor) 
            => ValorTotalCobrado = valor;
        public void AtualizarStatus(StatusFaturamentoEnum status) 
            => StatusFaturamento = status;
    }
}
