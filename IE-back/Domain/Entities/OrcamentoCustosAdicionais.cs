namespace Domain.Entities
{
    public class OrcamentoCustosAdicionais
    {
        public int IdCusto { get; private set; }
        public int IdOrcamento { get; private set; }
        public decimal ValorTaxaAlimentacao { get; private set; }
        public int IdDeslocamento { get; private set; }
        public int DistanciaKm { get; private set; }
        public decimal ValorAlimentacaoCalculado { get; private set; }
        public decimal ValorFreteCalculado { get; private set; }

        public RegrasDeslocamento RegrasDeslocamento { get; private set; }

        public Orcamentos Orcamento { get; private set; }

        public OrcamentoCustosAdicionais(
            int idOrcamento, 
            decimal valorTaxaAlimentacao, 
            int idDeslocamento, 
            int distanciaKm,
            decimal valorFreteCalculado,
            decimal valorAlimentacaoCalculado
        )
        {
            IdOrcamento = idOrcamento;
            ValorTaxaAlimentacao = valorTaxaAlimentacao;
            IdDeslocamento = idDeslocamento;
            DistanciaKm = distanciaKm;
            ValorFreteCalculado = valorFreteCalculado;
            ValorAlimentacaoCalculado = valorAlimentacaoCalculado;
        }

        public void AtualizarTaxaAlimentacao(decimal valorTaxa) => ValorTaxaAlimentacao = valorTaxa;
        public void AtualizarAlimentacaoCalculado(decimal valor) => ValorAlimentacaoCalculado = valor;
        public void AtualizarFreteCalculado(decimal valorFrete) => ValorFreteCalculado = valorFrete;
        public void AtualizarRegraDeslocamento(int regra) => IdDeslocamento = regra;
        public void AtualizarDistancia(int km) => DistanciaKm = km;

    }
}
