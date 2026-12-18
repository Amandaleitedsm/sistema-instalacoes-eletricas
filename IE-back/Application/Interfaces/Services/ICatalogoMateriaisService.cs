using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Response.Resumo;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface ICatalogoMateriaisService
    {
        Task Adicionar(CriarCatalogoMateriaisDTO dto, string webRootPath);
        Task Atualizar(int id, AtualizarCatalogoMateriaisDTO dto, string webRootPath);
        Task Delete(int id);
        Task<ResponseCatalogoMateriaisDTO> ObterPorId(int id);
        IEnumerable<ResponseResumoCatalogoMateriaisDTO >ObterPorNome(string name);
        IEnumerable<ResponseCatalogoMateriaisDTO> ObterPorCategoria(int idCategoria, int pagina, int tamanho);
        IEnumerable<ResponseResumoCatalogoMateriaisDTO> ObterTodos(int pagina, int tamanho);
    }
}
