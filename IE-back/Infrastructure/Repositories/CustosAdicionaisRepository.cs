using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class CustosAdicionaisRepository : ICustosAdicionaisRepository
    {
        private readonly AppDbContext _appDbContext;

        public CustosAdicionaisRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddCustosAdicionais(OrcamentoCustosAdicionais custosAdicionais)
        {
            _appDbContext.OrcamentoCustosAdicionais.Add(custosAdicionais);
            _appDbContext.SaveChanges();
        }

        public void DeleteCustosAdicionais(int id)
        {
            var entity = _appDbContext.OrcamentoCustosAdicionais.Find(id);
            if (entity != null)
            {
                _appDbContext.OrcamentoCustosAdicionais.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<OrcamentoCustosAdicionais> GetAllCustosAdicionais(int pagina, int tamanho)
            => _appDbContext.OrcamentoCustosAdicionais
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public OrcamentoCustosAdicionais GetCustosAdicionaisById(int id)
            => _appDbContext.OrcamentoCustosAdicionais.Find(id);
        
        public OrcamentoCustosAdicionais GetCustosAdicionaisByOrcamentoId(int orcamentoId)
            => _appDbContext.OrcamentoCustosAdicionais.FirstOrDefault(ca => ca.IdOrcamento == orcamentoId);

        public void UpdateCustosAdicionais()
        {
            _appDbContext.SaveChanges();
        }
    }
}
