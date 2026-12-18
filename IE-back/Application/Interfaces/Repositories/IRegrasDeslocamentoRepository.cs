using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IRegrasDeslocamentoRepository
    {
        void AddRegrasDeslocamento(RegrasDeslocamento regrasDeslocamento);
        void UpdateRegrasDeslocamento();
        void DeleteRegrasDeslocamento(int id);
        RegrasDeslocamento GetRegrasDeslocamentoById(int id);
        IEnumerable<RegrasDeslocamento> GetAllRegrasDeslocamento(int pagina, int tamanho);
        IEnumerable<RegrasDeslocamento> GetRegrasDeslocamentoByKmBase(int kmBase, int pagina, int tamanho);
    }
}
