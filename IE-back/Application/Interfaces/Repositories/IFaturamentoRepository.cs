using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IFaturamentoRepository
    {
        void AddFaturamento(OrcamentoFaturamento faturamento);
        void UpdateFaturamento();
        void DeleteFaturamento(int id);
        OrcamentoFaturamento GetFaturamentoById(int id);
        IEnumerable<OrcamentoFaturamento> GetAllFaturamentos(int pagina, int tamanho);
        OrcamentoFaturamento GetFaturamentoByOrcamentoId(int orcamentoId);
        IEnumerable<OrcamentoFaturamento> GetFaturamentoByTipoCobranca(TipoCobrancaEnum tipoCobranca, int pagina, int tamanho);
        IEnumerable<OrcamentoFaturamento> GetFaturamentoByStatus(StatusFaturamentoEnum status, int pagina, int tamanho);
        IEnumerable<OrcamentoFaturamento> GetFaturamentoByMetodoPagamento(MetodoPagamentoEnum metodoPagamento, int pagina, int tamanho);
    }
}
