using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class OrcamentoMateriaisRepository : IOrcamentoMateriaisRepository
    {
        private readonly AppDbContext _appDbContext;

        public OrcamentoMateriaisRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddOrcamentoMateriais(OrcamentoMateriais orcamentoMateriais)
        {
            _appDbContext.OrcamentoMateriais.Add(orcamentoMateriais);
            _appDbContext.SaveChanges();
        }

        public void DeleteOrcamentoMateriais(int id)
        {
            var entity = _appDbContext.OrcamentoMateriais.Find(id);
            if (entity != null)
            {
                _appDbContext.OrcamentoMateriais.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<OrcamentoMateriais> GetAllOrcamentoMateriais(int pagina, int tamanho)
            => _appDbContext.OrcamentoMateriais
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public OrcamentoMateriais GetOrcamentoMateriaisById(int id)
            => _appDbContext.OrcamentoMateriais.Find(id);

        public IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByItemServico(int itemServicoId, int pagina, int tamanho)
            => _appDbContext.OrcamentoMateriais
            .Where(om => om.IdItemServico == itemServicoId)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByMaterialId(int materialId, int pagina, int tamanho)
            => _appDbContext.OrcamentoMateriais
            .Where(om => om.IdMaterial == materialId)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByOrcamentoId(int orcamentoId, int pagina, int tamanho)
            => _appDbContext.OrcamentoMateriais
            .Where(om => om.IdOrcamento == orcamentoId)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByOrcamentoId(int orcamentoId)
        => _appDbContext.OrcamentoMateriais
            .Where(om => om.IdOrcamento == orcamentoId)
            .ToList();

        public void UpdateOrcamentoMateriais()
        {
            _appDbContext.SaveChanges();
        }
    }
}
