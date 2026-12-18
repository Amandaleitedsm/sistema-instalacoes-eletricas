using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IOrcamentosRepository
    {
        void AddOrcamento(Orcamentos orcamento);
        void UpdateOrcamento();
        void DeleteOrcamento(int id);
        Orcamentos GetOrcamentoById(int id);
        IEnumerable<Orcamentos> GetAllOrcamentos(int pagina, int tamanho);
        IEnumerable<Orcamentos> GetOrcamentosByClienteId(int clienteId, int pagina, int tamanho);
        IEnumerable<Orcamentos> GetOrcamentosByStatus(StatusOrcamentoEnum status, int pagina, int tamanho);
        IEnumerable<Orcamentos> GetOrcamentosByDataRange(DateTime dataInicial, DateTime dataFinal, int pagina, int tamanho);
    }
}
