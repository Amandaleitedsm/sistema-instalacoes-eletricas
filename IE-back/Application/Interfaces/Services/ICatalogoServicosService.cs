using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface ICatalogoServicosService
    {
        Task Adicionar(CriarCatalogoServicosDTO dto);
        Task Atualizar(int id, AtualizarCatalogoServicosDTO dto);
        Task Deletar(int id);
        Task<ResponseCatalogoServicosDTO> ObterPorId(int id);
        Task<IEnumerable<ResponseResumoServicosDTO>> ObterPorDescricao(string descricao);
        IEnumerable<ResponseResumoServicosDTO> ObterPorNivelDificuldade(int nivelDficuldade, int pagina, int tamanho);
        IEnumerable<ResponseResumoServicosDTO> ObterTodos(int pagina, int tamanho);
    }
}
