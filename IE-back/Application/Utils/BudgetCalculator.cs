using Domain.Entities;

namespace Application.Utils
{
    public static class BudgetCalculator
    {
        public static decimal CalcularAlimentacao(IEnumerable<OrcamentoServicos> servicos, decimal valorTaxa)
        {
            var valorTotal = 0.00m;
            if (servicos.Count() != 0)
            {
                foreach (var servico in servicos)
                {
                    var qtdFuncionarios = servico.QuantidadeAjudantes + 1;
                    var qtdDias = servico.TempoEstimadoDias;

                    valorTotal += (qtdFuncionarios * valorTaxa * qtdDias);
                }
            }
            return valorTotal;
        }

        public static decimal CalcularFrete(RegrasDeslocamento regra, int km)
        {
            var resto = km - regra.FranquiaKmIsento.Value;
            if (resto <= 0) return 0.00m;

            var adicionalKm = resto - regra.FranquiaKmBase;
            if (adicionalKm <= 0) return regra.ValorTaxaBase;

            var total = regra.ValorTaxaBase + adicionalKm * regra.ValorKmAdicional;

            if (regra.CobrarIdaEVolta == true) total *= 2;
            return total;
        }

        public static decimal CalcularValorTotalGeral(Orcamentos orcamento)
        {
            return orcamento.ValorTotalCustosAdicionais.Value + orcamento.ValorTotalMateriais.Value + orcamento.ValorTotalServicos.Value;
        }

        public static decimal DefinirValorAjudanteCobrado(CatalogoServicos servico)
        {
            var valor = 0.00m;
            if (servico.NivelDificuldade.ValorAjudante.HasValue) valor = servico.NivelDificuldade.ValorAjudante.Value;

            return valor;
        }
        public static decimal DefinirValorProfissionalCobrado(CatalogoServicos servico)
        {
            var valor = 0.00m;
            if (servico.NivelDificuldade.ValorProfissional.HasValue) valor = servico.NivelDificuldade.ValorProfissional.Value;

            return valor;
        }

        public static decimal CalcularSubtotalServicos(IEnumerable<OrcamentoServicos> servicosOrcamento)
        {
            var total = 0.00m;
            foreach (var servico in servicosOrcamento)
            {
                total += servico.Subtotal;
            }

            return total;
        }

        public static decimal CalcularSubtotal(decimal valorAjudanteCobrado, int quantidadeAjudantes, decimal valorProfissionalCobrado, int quantidadeServico, int tempoEstimadoDias)
        {
            return ((valorAjudanteCobrado * quantidadeAjudantes)
                    + valorProfissionalCobrado) * quantidadeServico * tempoEstimadoDias;
        }

        public static int CalcularTempoEstimadoDias(IEnumerable<OrcamentoServicos> servicosOrcamento)
        {
            var totalDias = 0;
            foreach (var servico in servicosOrcamento)
            {
                totalDias += servico.TempoEstimadoDias;
            }

            return totalDias;
        }

        public static decimal DefinirValorUnitarioCobrado(CatalogoMateriais material, decimal qtd)
        {
            if (material!.QuantidadeMinimaAtacado.HasValue && qtd > material!.QuantidadeMinimaAtacado.Value)
                return material!.PrecoAtacado!.Value;
            return material.PrecoUnitario;
        }

        public static decimal CalcularSubtotalMateriais(IEnumerable<OrcamentoMateriais> orcamentoMateriais)
        {
            var total = 0.00m;
            foreach (var materiais in orcamentoMateriais)
            {
                total = materiais.Subtotal;
            }

            return total;
        }

        public static decimal CalcularSubtotal(decimal valorUnitarioCobrado, decimal qtd) => valorUnitarioCobrado * qtd;
    }
}
