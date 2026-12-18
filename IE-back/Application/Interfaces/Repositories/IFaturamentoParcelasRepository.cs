using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IFaturamentoParcelasRepository
    {
        void AddFaturamentoParcelas(FaturamentoParcelas faturamentoParcelas);
        void UpdateFaturamentoParcelas();
        void DeleteFaturamentoParcelas(int id);
        FaturamentoParcelas GetFaturamentoParcelasById(int id);
        IEnumerable<FaturamentoParcelas> GetAllFaturamentoParcelas(int pagina, int tamanho);
        Task<IEnumerable<FaturamentoParcelas>> GetByPagasMesAno(int ano, int mes);
        IEnumerable<FaturamentoParcelas> GetFaturamentoParcelasByFaturamentoId(int faturamentoId, int pagina, int tamanho);
        IEnumerable<FaturamentoParcelas> GetFaturamentoParcelasByStatus(StatusPagamentoParcelaEnum status, int pagina, int tamanho);

    }
}
