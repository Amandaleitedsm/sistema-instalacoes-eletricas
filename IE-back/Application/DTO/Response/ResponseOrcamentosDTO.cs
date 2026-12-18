using Domain.Enums;

namespace Application.DTO.Response
{
    public class ResponseOrcamentosDTO
    {
        public int IdOrcamento { get; set; }
        public int IdCliente { get; set; }
        public DateTime? DataEmissao { get; set; }
        public StatusOrcamentoEnum StatusOrcamento { get; set; }
        public string DescricaoSolicitacao { get; set; }
        public int? PrevisaoDiasTrabalho { get; set; }
        public decimal? ValorTotalMateriais { get; set; }
        public decimal? ValorTotalServicos { get; set; }
        public decimal? ValorTotalCustosAdicionais { get; set; }
        public decimal? ValorTotalGeral { get; set; }
        public int? IdEndereco {  get; set; }
    }
}
