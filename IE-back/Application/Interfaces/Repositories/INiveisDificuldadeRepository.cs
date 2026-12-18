using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface INiveisDificuldadeRepository
    {
        void AddNivelDificuldade(NiveisDificuldade nivelDificuldade);
        void UpdateNivelDificuldade();
        void DeleteNivelDificuldade(int id);
        NiveisDificuldade GetNivelDificuldadeById(int id);
        IEnumerable<NiveisDificuldade> GetAllNiveisDificuldade(int pagina, int tamanho);
        NiveisDificuldade GetNivelDificuldadeByNomeNivel(string nome);
    }
}
