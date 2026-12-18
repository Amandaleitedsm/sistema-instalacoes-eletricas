using Application.DTO.Create;
using Application.DTO.Response.Resumo;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface IRegrasDeslocamentoService
    {
        void Adicionar(CriarRegrasDeslocamentoDTO dto);
        void Atualizar(int id, AtualizarRegrasDeslocamentoDTO dto);
        void Deletar(int id);
        ResponseRegrasDeslocamentoDTO ObterPorId(int id);
        IEnumerable<ResponseRegrasDeslocamentoDTO> ObterTodos(int pagina, int tamanho);
        IEnumerable<ResponseRegrasDeslocamentoDTO> ObterPorKmBase(int kmBase, int pagina, int tamanho);
    }
}
