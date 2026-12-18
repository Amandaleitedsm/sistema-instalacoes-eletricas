using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface ICategoriaMateriaisService
    {
        void Adicionar(CriarCategoriaMateriaisDTO dto);
        void Atualizar(int id, AtualizarCategoriaMateriaisDTO dto);
        void Delete(int id);
        IEnumerable<ResponseCategoriaMateriaisDTO> ObterTodos(int pagina, int tamanho);
        ResponseCategoriaMateriaisDTO ObterPorId(int id);
        IEnumerable<ResponseCategoriaMateriaisDTO> ObterPorNome(string nome);
    }
}
