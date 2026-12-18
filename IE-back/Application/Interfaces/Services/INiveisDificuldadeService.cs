using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface INiveisDificuldadeService
    {
        void Adicionar(CriarNiveisDificuldadeDTO dto);
        IEnumerable<ResponseNiveisDificuldadeDTO> ObterTodos(int pagina, int tamanho);
        void Atualizar(int id, AtualizarNiveisDificuldadeDTO dto);
        ResponseNiveisDificuldadeDTO ObterPorId(int id);
        void Deletar(int id);
    }
}
