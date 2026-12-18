using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IOrcamentoServicosRepository
    {
        void AddOrcamentoServicos(OrcamentoServicos orcamentoServicos);
        void UpdateOrcamentoServicos();
        void DeleteOrcamentoServicos(int id);
        OrcamentoServicos GetOrcamentoServicosById(int id);
        IEnumerable<OrcamentoServicos> GetAllOrcamentoServicos(int pagina, int tamanho);
        IEnumerable<OrcamentoServicos> GetOrcamentoServicosByOrcamentoId(int orcamentoId, int pagina, int tamanho);
        IEnumerable<OrcamentoServicos> GetOrcamentoServicosByOrcamentoId(int orcamentoId);
        IEnumerable<OrcamentoServicos> GetOrcamentoServicosByServicoId(int servicoId, int pagina, int tamanho);
        IEnumerable<OrcamentoServicos> GetOrcamentoServicosByQuantidadeAjudantes(int quantidadeAjudantes, int pagina, int tamanho);
    }
}
