using Domain.Enums;

namespace Application.DTO.Update
{
    public class AtualizarOrcamentosDTO
    {
        public StatusOrcamentoEnum? StatusOrcamento { get; set; }
        public string? DescricaoSolicitacao { get; set; }
        public DateTime? DataEmissao { get; set; }
        public int? IdEndereco { get; set; }
    }
}
