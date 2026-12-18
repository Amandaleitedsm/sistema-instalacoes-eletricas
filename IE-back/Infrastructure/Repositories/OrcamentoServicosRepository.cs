using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class OrcamentoServicosRepository : IOrcamentoServicosRepository
    {
        private readonly AppDbContext _appDbContext;

        public OrcamentoServicosRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddOrcamentoServicos(OrcamentoServicos orcamentoServicos)
        {
            _appDbContext.OrcamentoServicos.Add(orcamentoServicos);
            _appDbContext.SaveChanges();
        }

        public void DeleteOrcamentoServicos(int id)
        {
            var entity = _appDbContext.OrcamentoServicos.Find(id);
            if (entity != null)
            {
                _appDbContext.OrcamentoServicos.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<OrcamentoServicos> GetAllOrcamentoServicos(int pagina, int tamanho)
            => _appDbContext.OrcamentoServicos
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public OrcamentoServicos GetOrcamentoServicosById(int id)
            => _appDbContext.OrcamentoServicos.Find(id);
        
        public IEnumerable<OrcamentoServicos> GetOrcamentoServicosByOrcamentoId(int orcamentoId, int pagina, int tamanho)
            => _appDbContext.OrcamentoServicos
            .Where(os => os.IdOrcamento == orcamentoId)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public IEnumerable<OrcamentoServicos> GetOrcamentoServicosByOrcamentoId(int orcamentoId)
        => _appDbContext.OrcamentoServicos
            .Where(os => os.IdOrcamento == orcamentoId)
            .ToList();

        public IEnumerable<OrcamentoServicos> GetOrcamentoServicosByQuantidadeAjudantes(int quantidadeAjudantes, int pagina, int tamanho)
            => _appDbContext.OrcamentoServicos
            .Where(os => os.QuantidadeAjudantes == quantidadeAjudantes)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public IEnumerable<OrcamentoServicos> GetOrcamentoServicosByServicoId(int servicoId, int pagina, int tamanho)
            => _appDbContext.OrcamentoServicos
            .Where(os => os.IdServico == servicoId)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public void UpdateOrcamentoServicos()
        {
            _appDbContext.SaveChanges();
        }
    }
}
