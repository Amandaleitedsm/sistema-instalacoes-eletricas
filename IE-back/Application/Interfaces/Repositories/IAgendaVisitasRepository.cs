using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IAgendaVisitasRepository
    {
        void AddAgendaVisitas(AgendaVisitas agendaVisitas);
        void UpdateAgendaVisitas();
        void DeleteAgendaVisitas(int id);
        AgendaVisitas GetAgendaVisitasById(int id);
        IEnumerable<AgendaVisitas> GetAllAgendaVisitas(int pagina, int tamanho);
        IEnumerable<AgendaVisitas> GetNextAgendaVisitas(int qtd);
        IEnumerable<AgendaVisitas> GetAgendaVisitasByDate(DateTime date);
    }
}
