using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class RegrasDeslocamentoRepository : IRegrasDeslocamentoRepository
    {
        private readonly AppDbContext _appDbContext;

        public RegrasDeslocamentoRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddRegrasDeslocamento(RegrasDeslocamento regrasDeslocamento)
        {
            _appDbContext.RegrasDeslocamento.Add(regrasDeslocamento);
            _appDbContext.SaveChanges();
        }

        public void DeleteRegrasDeslocamento(int id)
        {
            var entity = _appDbContext.RegrasDeslocamento.Find(id);
            if (entity != null)
            {
                _appDbContext.RegrasDeslocamento.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<RegrasDeslocamento> GetAllRegrasDeslocamento(int pagina, int tamanho)
            => _appDbContext.RegrasDeslocamento
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();

        public RegrasDeslocamento GetRegrasDeslocamentoById(int id)
            => _appDbContext.RegrasDeslocamento.Find(id);
        
        public IEnumerable<RegrasDeslocamento> GetRegrasDeslocamentoByKmBase(int kmBase, int pagina, int tamanho)
            => _appDbContext.RegrasDeslocamento
                .Where(r => r.FranquiaKmBase == kmBase)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToList();
        
        public void UpdateRegrasDeslocamento()
        {
            _appDbContext.SaveChanges();
        }
    }
}
