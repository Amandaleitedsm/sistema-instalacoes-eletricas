namespace Domain.Entities
{
    public class RegrasDeslocamento
    {
        public int IdRegra { get; private set; }
        public string NomeRegra { get; private set; }
        public int? FranquiaKmIsento { get; private set; }
        public int FranquiaKmBase { get; private set; }
        public decimal ValorTaxaBase { get; private set; }
        public decimal ValorKmAdicional { get; private set; }
        public bool CobrarIdaEVolta { get; private set; }

        public ICollection<OrcamentoCustosAdicionais> CustosAdicionais { get; set; } = new List<OrcamentoCustosAdicionais>();

        public RegrasDeslocamento(string nomeRegra, int franquiaKmBase, Decimal valorKmAdicional, Decimal valorTaxaBase, bool cobrarIdaEVolta)
        {
            NomeRegra = nomeRegra;
            FranquiaKmBase = franquiaKmBase;
            ValorKmAdicional = valorKmAdicional;
            ValorTaxaBase = valorTaxaBase;
            CobrarIdaEVolta = cobrarIdaEVolta;
        }

        public void AdicionarKmIsento(int km) => FranquiaKmIsento = km;
        public void AtualizarKmBase(int km) => FranquiaKmBase = km;
        public void AtualizarNomeRegra(string nomeRegra) => NomeRegra = nomeRegra;
        public void AtualizarValorTaxaBase(decimal valorTaxaBase) => ValorTaxaBase = valorTaxaBase;
        public void AtualizarValorKmAdicional(decimal valorKmAdicional) => ValorKmAdicional = valorKmAdicional;
        public void AtualizarCobrarIdaEVolta() => CobrarIdaEVolta = !CobrarIdaEVolta;
    }
}
