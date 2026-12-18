using Domain.Enums;

namespace Domain.Entities
{
    public class Orcamentos
    {
        public int IdOrcamento { get; private set; }
        public int IdCliente { get; private set; }
        public DateTime? DataEmissao { get; private set; } 
        public StatusOrcamentoEnum StatusOrcamento { get; private set; } 
        public string DescricaoSolicitacao { get; private set; }
        public int? PrevisaoDiasTrabalho { get; private set; }
        public decimal? ValorTotalMateriais { get; private set; }
        public decimal? ValorTotalServicos { get; private set; }
        public decimal? ValorTotalCustosAdicionais { get; private set; }
        public decimal? ValorTotalGeral { get; private set; }
        public int? IdEndereco {  get; private set; }

        public Clientes Cliente { get; private set; }
        public EnderecosClientes EnderecosClientes { get; private set; }

        public ICollection<OrcamentoServicos> Servicos { get; set; } = new List<OrcamentoServicos>();
        public ICollection<OrcamentoMateriais> Materiais { get; set; } = new List<OrcamentoMateriais>();
        public ICollection<OrcamentoCustosAdicionais> CustosAdicionais { get; set; } = new List<OrcamentoCustosAdicionais>();
        public ICollection<AgendaVisitas> AgendaVisitas { get; set; } = new List<AgendaVisitas>();
        public ICollection<OrcamentoFaturamento> Faturamento { get; set; } = new List<OrcamentoFaturamento>();

        public Orcamentos(int idCliente, string descricaoSolicitacao, StatusOrcamentoEnum statusOrcamento)
        {
            IdCliente = idCliente;
            DescricaoSolicitacao = descricaoSolicitacao;
            StatusOrcamento = statusOrcamento;
        }

        public void AtualizarStatus(StatusOrcamentoEnum status) => StatusOrcamento = status;
        public void AtualizarDescricaoSolicitacao(string descricaoSolicitacao) => DescricaoSolicitacao = descricaoSolicitacao;
        public void AtualizarPrevisaoDiasTrabalho(int previsao) => PrevisaoDiasTrabalho = previsao;
        public void AtualizarValorTotalMateriais(decimal valor) => ValorTotalMateriais = valor;
        public void AtualizarValorTotalServicos(decimal valor) => ValorTotalServicos = valor;
        public void AtualizarValorTotalCustosAdicionais(decimal valor) => ValorTotalCustosAdicionais = valor;
        public void AtualizarValorTotalGeral() => 
            ValorTotalGeral = ValorTotalCustosAdicionais + ValorTotalMateriais + ValorTotalServicos;
        public void AtualizarDataEmissao(DateTime data) => DataEmissao = data;
        public void AtualizarEndereco(int id) => IdEndereco = id;

    }
}
