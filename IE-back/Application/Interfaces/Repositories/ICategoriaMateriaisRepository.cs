using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICategoriaMateriaisRepository
    {
        void AddCategoriaMateriais(CategoriaMateriais categoriaMateriais);
        void UpdateCategoriaMateriais();
        void DeleteCategoriaMateriais(int id);
        CategoriaMateriais GetCategoriaMateriaisById(int id);
        IEnumerable<CategoriaMateriais> GetCategoriaMateriaisByName(string name);
        CategoriaMateriais GetCategoriaMateriaisByExactName(string name);
        IEnumerable<CategoriaMateriais> GetAllCategoriaMateriais(int pagina, int tamanho);
    }
}
