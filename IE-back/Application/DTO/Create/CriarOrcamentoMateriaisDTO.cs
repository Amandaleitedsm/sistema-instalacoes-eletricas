namespace Application.DTO.Create
{
    public class CriarOrcamentoMateriaisDTO
    {
        public int IdOrcamento { get; set; }
        public int IdItemServico { get; set; }
        public int IdMaterial { get; set; }
        public decimal Quantidade { get; set; }
    }
}
