using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CatalogoMateriaisRepository : ICatalogoMateriaisRepository
    {
        private readonly AppDbContext _appDbContext;

        public CatalogoMateriaisRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddCatalogoMateriais(CatalogoMateriais catalogoMateriais)
        {
            _appDbContext.CatalogoMateriais.Add(catalogoMateriais);
            _appDbContext.SaveChanges();
        }

        public void DeleteCatalogoMateriais(int id)
        {
            var entity = _appDbContext.CatalogoMateriais.Find(id);
            if (entity != null)
            {
                _appDbContext.CatalogoMateriais.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<CatalogoMateriais> GetAllCatalogoMateriais(int pagina, int tamanho)
            => _appDbContext.CatalogoMateriais
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();
        
        public IEnumerable<CatalogoMateriais> GetCatalogoMateriaisByCategory(int idCategoria, int pagina, int tamanho)
            => _appDbContext.CatalogoMateriais
                .Where(c => c.IdCategoria == idCategoria)
                .Skip((pagina - 1) * tamanho)             
                .Take(tamanho)
                .ToList();

        public CatalogoMateriais GetCatalogoMateriaisByExactName(string name)
        {
            return _appDbContext.CatalogoMateriais
                .Where(c => c.DescricaoMaterial.ToLower() == name.ToLower())
                .SingleOrDefault();
        }

        public async Task<CatalogoMateriais?> GetCatalogoMateriaisById(int id)
        {
            return await _appDbContext.CatalogoMateriais
                .Include(c => c.Categoria)
                .FirstOrDefaultAsync(cm => cm.IdMaterial == id);
        }

        public IEnumerable<CatalogoMateriais> GetCatalogoMateriaisByName(string name)
        {
            return _appDbContext.CatalogoMateriais
                .Where(c => c.DescricaoMaterial.ToLower().Contains(name.ToLower()))
                .ToList();
        }

        public void UpdateCatalogoMateriais()
        {
            _appDbContext.SaveChanges();
        }
    }
}
