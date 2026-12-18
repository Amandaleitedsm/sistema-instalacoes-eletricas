using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface IAgendaVisitasService
    {
        Task Adicionar(CriarAgendaVisitasDTO dto);
        void Atualizar(int id, AtualizarAgendaVisitasDTO dto);
        void Deletar(int id);
        ResponseAgendaVisitasDTO ObterPorId(int id);
        IEnumerable<ResponseAgendaVisitasDTO> ObterTodos(int pagina, int tamanho);
        IEnumerable<ResponseAgendaVisitasDTO> ObterProximas(int qtd);
        IEnumerable<ResponseAgendaVisitasDTO> ObterPorData(DateTime date);
    }
}
