using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IFaturamentoParcelasService
    {
        void Adicionar(CriarFaturamentoParcelasDTO dto);
        void Atualizar(int id, AtualizarFaturamentoParcelasDTO dto);
        void Deletar(int id);
        ResponseFaturamentoParcelasDTO ObterPorId(int id);
        IEnumerable<ResponseFaturamentoParcelasDTO> ObterTodos(int pagina, int tamanho);
        Task<IEnumerable<ResponseFaturamentoParcelasDTO>> ObterPagasPorMesAno(int ano, int mes);
        IEnumerable<ResponseFaturamentoParcelasDTO> ObterPorFaturamentoId(int faturamentoId, int pagina, int tamanho);
        IEnumerable<ResponseFaturamentoParcelasDTO> ObterPorStatus(StatusPagamentoParcelaEnum status, int pagina, int tamanho);

    }
}
