using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface ICustosAdicionaisService
    {
        void Adicionar(CriarCustosAdicionaisDTO dto);
        void Atualizar(int id, AtualizarCustosAdicionaisDTO dto);
        void Deletar(int id);
        ResponseCustosAdicionaisDTO ObterPorId(int id);
        IEnumerable<ResponseCustosAdicionaisDTO> ObterTodos(int pagina, int tamanho);
        ResponseCustosAdicionaisDTO ObterPorOrcamentoId(int orcamentoId);
    }
}
