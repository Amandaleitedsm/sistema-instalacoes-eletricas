using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CatalogoServicosRepository : ICatalogoServicosRepository
    {
        private readonly AppDbContext _appDbContext;

        public CatalogoServicosRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddCatalogoServicos(CatalogoServicos catalogoServicos)
        {
            _appDbContext.CatalogoServicos.Add(catalogoServicos);
            _appDbContext.SaveChanges();
        }

        public void DeleteCatalogoServicos(int id)
        {
            var entity = _appDbContext.CatalogoServicos.Find(id);
            if (entity != null)
            {
                _appDbContext.CatalogoServicos.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<CatalogoServicos> GetAllCatalogoServicos(int pagina, int tamanho)
        {
            return _appDbContext.CatalogoServicos
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();
        }

        public async Task<IEnumerable<CatalogoServicos?>> GetCatalogoServicosByDescription(string description)
        {
            return await _appDbContext.CatalogoServicos
            .Include(cs => cs.NivelDificuldade)
            .Where(c =>
                c.DescricaoServico.ToLower().Contains(description.ToLower()))
            .ToListAsync();
        }

        public CatalogoServicos? GetCatalogoServicosByExactDescription(string description)
        {
            return _appDbContext.CatalogoServicos
            .Include(cs => cs.NivelDificuldade)
            .Where(c =>
                c.DescricaoServico.ToLower() == description.ToLower())
            .SingleOrDefault();
        }

        public async Task<CatalogoServicos?> GetCatalogoServicosById(int id)
        {
            return await _appDbContext.CatalogoServicos
                .Include(cs => cs.NivelDificuldade)
                .FirstOrDefaultAsync(cs => cs.IdServico == id);
        }

        public IEnumerable<CatalogoServicos> GetCatalogoServicosByNivelDificuldade(int nivelDificuldade, int pagina, int tamanho) 
            =>  _appDbContext.CatalogoServicos
                .Where(c => c.NivelDificuldade.IdDificuldade == nivelDificuldade)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();

        public void UpdateCatalogoServicos()
        {
            _appDbContext.SaveChanges();
        }
    }
}
