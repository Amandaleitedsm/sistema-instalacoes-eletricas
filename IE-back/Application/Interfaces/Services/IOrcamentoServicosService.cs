using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface IOrcamentoServicosService
    {
        Task Adicionar(CriarOrcamentoServicosDTO dto);
        void Atualizar(int id, AtualizarOrcamentoServicosDTO dto);
        void Deletar(int id);
        ResponseOrcamentoServicosDTO ObterPorId(int id);
        IEnumerable<ResponseOrcamentoServicosDTO> ObterTodos(int pagina, int tamanho);
        IEnumerable<ResponseOrcamentoServicosDTO> ObterPorOrcamentoId(int orcamentoId, int pagina, int tamanho);
        IEnumerable<ResponseOrcamentoServicosDTO> ObterPorServicoId(int servicoId, int pagina, int tamanho);
        IEnumerable<ResponseOrcamentoServicosDTO> ObterPorQuantidadeAjudantes(int quantidadeAjudantes, int pagina, int tamanho);
    }
}
