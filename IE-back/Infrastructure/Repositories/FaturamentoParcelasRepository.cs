using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class FaturamentoParcelasRepository : IFaturamentoParcelasRepository
    {
        private readonly AppDbContext _appDbContext;

        public FaturamentoParcelasRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddFaturamentoParcelas(FaturamentoParcelas faturamentoParcelas)
        {
            _appDbContext.FaturamentoParcelas.Add(faturamentoParcelas);
            _appDbContext.SaveChanges();
        }

        public void DeleteFaturamentoParcelas(int id)
        {
            var entity = _appDbContext.FaturamentoParcelas.Find(id);
            if (entity != null)
            {
                _appDbContext.FaturamentoParcelas.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<FaturamentoParcelas> GetAllFaturamentoParcelas(int pagina, int tamanho)
            => _appDbContext.FaturamentoParcelas
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public async Task<IEnumerable<FaturamentoParcelas>> GetByPagasMesAno(int ano, int mes)
        {
            return await _appDbContext.FaturamentoParcelas
            .Where(p => p.DataPagamento != null &&
                        p.DataPagamento.Year == ano &&
                        p.DataPagamento.Month == mes)
            .ToListAsync();
        }

        public IEnumerable<FaturamentoParcelas> GetFaturamentoParcelasByFaturamentoId(int faturamentoId, int pagina, int tamanho)
            => _appDbContext.FaturamentoParcelas
            .Where(fp => fp.IdFaturamento == faturamentoId)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public FaturamentoParcelas GetFaturamentoParcelasById(int id)
            => _appDbContext.FaturamentoParcelas.Find(id);
        
        public IEnumerable<FaturamentoParcelas> GetFaturamentoParcelasByStatus(StatusPagamentoParcelaEnum status, int pagina, int tamanho)
            => _appDbContext.FaturamentoParcelas
            .Where(fp => fp.StatusPagamento == status)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public void UpdateFaturamentoParcelas()
        {
            _appDbContext.SaveChanges();
        }
    }
}
