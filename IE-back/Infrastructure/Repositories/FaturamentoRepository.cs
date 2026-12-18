using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    public class FaturamentoRepository : IFaturamentoRepository
    {
        private readonly AppDbContext _appDbContext;

        public FaturamentoRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddFaturamento(OrcamentoFaturamento faturamento)
        {
            _appDbContext.OrcamentoFaturamento.Add(faturamento);
            _appDbContext.SaveChanges();
        }

        public void DeleteFaturamento(int id)
        {
            var entity = _appDbContext.OrcamentoFaturamento.Find(id);
            if (entity != null)
            {
                _appDbContext.OrcamentoFaturamento.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<OrcamentoFaturamento> GetAllFaturamentos(int pagina, int tamanho)
            => _appDbContext.OrcamentoFaturamento
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public OrcamentoFaturamento GetFaturamentoById(int id)
            => _appDbContext.OrcamentoFaturamento.Find(id);

        public IEnumerable<OrcamentoFaturamento> GetFaturamentoByMetodoPagamento(MetodoPagamentoEnum metodoPagamento, int pagina, int tamanho)
            => _appDbContext.OrcamentoFaturamento
            .Where(f => f.MetodoPagamento == metodoPagamento)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public OrcamentoFaturamento GetFaturamentoByOrcamentoId(int orcamentoId)
            => _appDbContext.OrcamentoFaturamento.FirstOrDefault(f => f.IdOrcamento == orcamentoId);

        public IEnumerable<OrcamentoFaturamento> GetFaturamentoByStatus(StatusFaturamentoEnum status, int pagina, int tamanho)
            => _appDbContext.OrcamentoFaturamento.Where(f => f.StatusFaturamento == status)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public IEnumerable<OrcamentoFaturamento> GetFaturamentoByTipoCobranca(TipoCobrancaEnum tipoCobranca, int pagina, int tamanho)
            => _appDbContext.OrcamentoFaturamento
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .Where(f => f.TipoCobranca == tipoCobranca)
            .ToList();

        public void UpdateFaturamento()
        {
            _appDbContext.SaveChanges();
        }
    }
}
