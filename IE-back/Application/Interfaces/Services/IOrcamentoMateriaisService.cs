using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface IOrcamentoMateriaisService
    {
        Task Adicionar(CriarOrcamentoMateriaisDTO dto);
        Task Atualizar(int id, AtualizarOrcamentoMateriaisDTO dto);
        void Deletar(int id);
        ResponseOrcamentoMateriaisDTO ObterPorId(int id);
        IEnumerable<ResponseOrcamentoMateriaisDTO> ObterTodos(int pagina, int tamanho);
        IEnumerable<ResponseOrcamentoMateriaisDTO> ObterPorOrcamentoId(int orcamentoId, int pagina, int tamanho);
        IEnumerable<ResponseOrcamentoMateriaisDTO> ObterPorMaterialId(int materialId, int pagina, int tamanho);
        IEnumerable<ResponseOrcamentoMateriaisDTO> ObterPorItemServico(int itemServicoId, int pagina, int tamanho);
    }
}
