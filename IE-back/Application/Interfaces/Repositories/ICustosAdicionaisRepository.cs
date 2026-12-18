using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICustosAdicionaisRepository
    {
        void AddCustosAdicionais(OrcamentoCustosAdicionais custosAdicionais);
        void UpdateCustosAdicionais();
        void DeleteCustosAdicionais(int id);
        OrcamentoCustosAdicionais GetCustosAdicionaisById(int id);
        IEnumerable<OrcamentoCustosAdicionais> GetAllCustosAdicionais(int pagina, int tamanho);
        OrcamentoCustosAdicionais GetCustosAdicionaisByOrcamentoId(int orcamentoId);
    }
}
