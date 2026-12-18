using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IOrcamentosService
    {
        void Adicionar(CriarOrcamentosDTO dto);
        Task Atualizar(int id, AtualizarOrcamentosDTO dto);
        void Deletar(int id);
        ResponseOrcamentosDTO ObterPorId(int id);
        IEnumerable<ResponseOrcamentosDTO> ObterTodos(int pagina, int tamanho);
        IEnumerable<ResponseOrcamentosDTO> ObterPorClienteId(int clienteId, int pagina, int tamanho);
        IEnumerable<ResponseOrcamentosDTO> ObterPorStatus(StatusOrcamentoEnum status, int pagina, int tamanho);
        IEnumerable<ResponseOrcamentosDTO> ObterPorDataRange(DateTime dataInicial, DateTime dataFinal, int pagina, int tamanho);
    }
}
