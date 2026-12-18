using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    public class OrcamentosRepository : IOrcamentosRepository
    {
        private readonly AppDbContext _appDbContext;

        public OrcamentosRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddOrcamento(Orcamentos orcamento)
        {
            _appDbContext.Orcamentos.Add(orcamento);
            _appDbContext.SaveChanges();
        }

        public void DeleteOrcamento(int id)
        {
            var entity = _appDbContext.Orcamentos.Find(id);
            if (entity != null) {
                _appDbContext.Orcamentos.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<Orcamentos> GetAllOrcamentos(int pagina, int tamanho)
        {
            return _appDbContext.Orcamentos
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();
        }

        public Orcamentos GetOrcamentoById(int id)
        {
            return _appDbContext.Orcamentos.Find(id);
        }

        public IEnumerable<Orcamentos> GetOrcamentosByClienteId(int clienteId, int pagina, int tamanho)
        {
            return _appDbContext.Orcamentos
                .Where(o => o.IdCliente == clienteId)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();
        }

        public IEnumerable<Orcamentos> GetOrcamentosByDataRange(DateTime dataInicial, DateTime dataFinal, int pagina, int tamanho)
        {
            return _appDbContext.Orcamentos
                .Where(o => o.DataEmissao >= dataInicial && o.DataEmissao <= dataFinal)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();
        }

        public IEnumerable<Orcamentos> GetOrcamentosByStatus(StatusOrcamentoEnum status, int pagina, int tamanho)
        {
            return _appDbContext.Orcamentos
                .Where(o => o.StatusOrcamento == status)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();
        }

        public void UpdateOrcamento()
        {
            _appDbContext.SaveChanges();
        }
    }
}
