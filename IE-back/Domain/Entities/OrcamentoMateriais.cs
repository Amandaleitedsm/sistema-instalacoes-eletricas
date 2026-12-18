namespace Domain.Entities
{
    public class OrcamentoMateriais
    {
        public int IdItemMaterial { get; private set; }
        public int IdOrcamento { get; private set; }
        public int IdItemServico { get; private set; }
        public int IdMaterial { get; private set; }
        public decimal Quantidade { get; private set; }
        public decimal ValorUnitarioCobrado { get; private set; }
        public decimal Subtotal { get; private set; }

        public Orcamentos Orcamento { get; private set; }
        public CatalogoMateriais Material { get; private set; }
        public OrcamentoServicos ItemServico { get; private set; }

        public OrcamentoMateriais(
            int idOrcamento,
            int idItemServico,
            int idMaterial,
            decimal quantidade,
            decimal valorUnitarioCobrado
        )
        {
            IdOrcamento = idOrcamento;
            IdItemServico = idItemServico;
            IdMaterial = idMaterial;
            Quantidade = quantidade;
            ValorUnitarioCobrado = valorUnitarioCobrado;
        }

        public void AtualizarSubtotal(decimal subtotal) => Subtotal = subtotal;

        public void AtualizarValorUnitarioCobrado(decimal valor) => ValorUnitarioCobrado = valor;

        public void AtualizarQuantidade(decimal quantidade) => Quantidade = quantidade;
    }
}
