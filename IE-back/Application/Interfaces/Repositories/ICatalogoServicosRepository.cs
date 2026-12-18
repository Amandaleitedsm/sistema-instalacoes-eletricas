using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICatalogoServicosRepository
    {
        void AddCatalogoServicos(CatalogoServicos catalogoServicos);
        void UpdateCatalogoServicos();
        void DeleteCatalogoServicos(int id);
        Task<CatalogoServicos?> GetCatalogoServicosById(int id);
        Task<IEnumerable<CatalogoServicos?>> GetCatalogoServicosByDescription(string description);
        CatalogoServicos? GetCatalogoServicosByExactDescription(string description);
        IEnumerable<CatalogoServicos> GetCatalogoServicosByNivelDificuldade(int nivelDificuldade, int pagina, int tamanho);
        IEnumerable<CatalogoServicos> GetAllCatalogoServicos(int pagina, int tamanho);
    }
}
