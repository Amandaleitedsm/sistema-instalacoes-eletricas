using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICatalogoMateriaisRepository
    {
        void AddCatalogoMateriais(CatalogoMateriais catalogoMateriais);
        void UpdateCatalogoMateriais();
        void DeleteCatalogoMateriais(int id);
        Task<CatalogoMateriais?> GetCatalogoMateriaisById(int id);
        IEnumerable<CatalogoMateriais> GetCatalogoMateriaisByName(string name);
        CatalogoMateriais GetCatalogoMateriaisByExactName(string name);
        IEnumerable<CatalogoMateriais> GetCatalogoMateriaisByCategory(int idCategoria, int pagina, int tamanho);
        IEnumerable<CatalogoMateriais> GetAllCatalogoMateriais(int pagina, int tamanho);
    }
}
