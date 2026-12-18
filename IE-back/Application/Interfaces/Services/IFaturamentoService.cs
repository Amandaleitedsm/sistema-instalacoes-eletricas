using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IFaturamentoService
    {
        void Adicionar(CriarFaturamentoDTO dto);
        void Atualizar(int id, AtualizarFaturamentoDTO dto);
        void Deletar(int id);
        ResponseFaturamentoDTO ObterPorId(int id);
        IEnumerable<ResponseFaturamentoDTO> ObterTodos(int pagina, int tamanho);
        ResponseFaturamentoDTO ObterPorOrcamentoId(int orcamentoId);
        IEnumerable<ResponseFaturamentoDTO> ObterPorTipoCobranca(TipoCobrancaEnum tipoCobranca, int pagina, int tamanho);
        IEnumerable<ResponseFaturamentoDTO> ObterPorStatus(StatusFaturamentoEnum status, int pagina, int tamanho);
        IEnumerable<ResponseFaturamentoDTO> ObterPorMetodoPagamento(MetodoPagamentoEnum metodoPagamento, int pagina, int tamanho);
    }
}
