namespace Application.DTO.Response
{
    public class ResponseCatalogoServicosDTO
    {
        public int IdServico { get; set; }
        public string DescricaoServico { get; set; }
        public int IdDificuldade { get; set; }
        public ResponseNiveisDificuldadeDTO NivelDificuldade { get; set; }
    }
}
