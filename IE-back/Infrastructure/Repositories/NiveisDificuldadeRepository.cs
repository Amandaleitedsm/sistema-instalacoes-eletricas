using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class NiveisDificuldadeRepository : INiveisDificuldadeRepository
    {
        private readonly AppDbContext _appDbContext;
        public NiveisDificuldadeRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public void AddNivelDificuldade(NiveisDificuldade nivelDificuldade)
        {
            _appDbContext.NiveisDificuldades.Add(nivelDificuldade);
            _appDbContext.SaveChanges();
        }

        public void DeleteNivelDificuldade(int id)
        {
            var entity = _appDbContext.NiveisDificuldades.Find(id);
            if (entity != null)
            {
                _appDbContext.NiveisDificuldades.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<NiveisDificuldade> GetAllNiveisDificuldade(int pagina, int tamanho) 
            => _appDbContext.NiveisDificuldades
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public NiveisDificuldade GetNivelDificuldadeById(int id) => _appDbContext.NiveisDificuldades.Find(id);
        public NiveisDificuldade GetNivelDificuldadeByNomeNivel(string nome) 
            => _appDbContext.NiveisDificuldades.Where(nd => nd.NomeNivel == nome).FirstOrDefault();

        public void UpdateNivelDificuldade()
        {
            _appDbContext.SaveChanges(); 
        }
    }
}
