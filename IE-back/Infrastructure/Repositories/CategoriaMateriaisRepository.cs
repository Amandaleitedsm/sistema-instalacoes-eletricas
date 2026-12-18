using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class CategoriaMateriaisRepository : ICategoriaMateriaisRepository
    {
        private readonly AppDbContext _appDbContext;

        public CategoriaMateriaisRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddCategoriaMateriais(CategoriaMateriais categoriaMateriais)
        {
            _appDbContext.CategoriaMateriais.Add(categoriaMateriais);
            _appDbContext.SaveChanges();
        }

        public void DeleteCategoriaMateriais(int id)
        {
            var entity = _appDbContext.CategoriaMateriais.Find(id);
            if (entity != null)
            {
                _appDbContext.CategoriaMateriais.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<CategoriaMateriais> GetAllCategoriaMateriais(int pagina, int tamanho) 
            => _appDbContext.CategoriaMateriais
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public CategoriaMateriais GetCategoriaMateriaisByExactName(string name)
        {
            return _appDbContext.CategoriaMateriais
                .FirstOrDefault(c => c.NomeCategoria.ToLower() == name.ToLower());
        }

        public CategoriaMateriais GetCategoriaMateriaisById(int id)
        {
            return _appDbContext.CategoriaMateriais
                .FirstOrDefault(c => c.IdCategoria == id);
        }
        
        public void UpdateCategoriaMateriais()
        {
            _appDbContext.SaveChanges();
        }

        IEnumerable<CategoriaMateriais> ICategoriaMateriaisRepository.GetCategoriaMateriaisByName(string name)
        {
            return _appDbContext.CategoriaMateriais
                .Where(c => c.NomeCategoria.ToLower().Contains(name.ToLower()))
                .ToList();
        }
    }
}
