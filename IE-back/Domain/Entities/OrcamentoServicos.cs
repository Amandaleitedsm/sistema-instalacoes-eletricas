namespace Domain.Entities
{
    public class OrcamentoServicos
    {
        public int IdItemServico { get; private set; }
        public int IdOrcamento { get; private set; }
        public int IdServico { get; private set; }
        public int QuantidadeServico { get; private set; }
        public int TempoEstimadoDias { get; private set; }
        public decimal ValorProfissionalCobrado { get; private set; }
        public int QuantidadeAjudantes { get; private set; }
        public decimal ValorAjudanteCobrado { get; private set; } 
        public decimal Subtotal { get; private set; }

        public Orcamentos Orcamento { get; private set; }
        public CatalogoServicos Servico { get; private set; }
        public ICollection<OrcamentoMateriais> Materiais { get; set; } = new List<OrcamentoMateriais>();

        public OrcamentoServicos(
            int idOrcamento,
            int idServico, 
            int quantidadeServico, 
            int tempoEstimadoDias, 
            decimal valorProfissionalCobrado, 
            int quantidadeAjudantes,
            decimal valorAjudanteCobrado
        )
        {
            IdOrcamento = idOrcamento;
            IdServico = idServico;
            QuantidadeServico = quantidadeServico;
            TempoEstimadoDias = tempoEstimadoDias;
            ValorProfissionalCobrado = valorProfissionalCobrado;
            QuantidadeAjudantes = quantidadeAjudantes;
            ValorAjudanteCobrado = valorAjudanteCobrado;
        }

        public void AtualizarQuantidadeServico(int quantidade) => QuantidadeServico = quantidade;
        public void AtualizarTempoEstimadoDias(int dias) => TempoEstimadoDias = dias;
        public void AtualizarValorProfissionalCobrado(decimal valor) => ValorProfissionalCobrado = valor;
        public void AtualizarValorAjudanteCobrado(decimal valor) => ValorAjudanteCobrado = valor;
        public void AtualizarQuantidadeAjudantes(int quantidade) => QuantidadeAjudantes = quantidade;
        public void AtualizarSubtotal(decimal subtotal)
            => Subtotal = subtotal;

    }
}
