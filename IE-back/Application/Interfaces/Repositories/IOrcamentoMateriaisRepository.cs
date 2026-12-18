using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IOrcamentoMateriaisRepository
    {
        void AddOrcamentoMateriais(OrcamentoMateriais orcamentoMateriais);
        void UpdateOrcamentoMateriais();
        void DeleteOrcamentoMateriais(int id);
        OrcamentoMateriais GetOrcamentoMateriaisById(int id);
        IEnumerable<OrcamentoMateriais> GetAllOrcamentoMateriais(int pagina, int tamanho);
        IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByOrcamentoId(int orcamentoId, int pagina, int tamanho);
        IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByOrcamentoId(int orcamentoId);
        IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByMaterialId(int materialId, int pagina, int tamanho);
        IEnumerable<OrcamentoMateriais> GetOrcamentoMateriaisByItemServico(int itemServicoId, int pagina, int tamanho);
    }
}
