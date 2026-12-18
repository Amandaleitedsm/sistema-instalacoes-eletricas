using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class AgendaVisitasRepository : IAgendaVisitasRepository
    {
        private readonly AppDbContext _appDbContext;

        public AgendaVisitasRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddAgendaVisitas(AgendaVisitas agendaVisitas)
        {
            _appDbContext.AgendaVisitas.Add(agendaVisitas);
            _appDbContext.SaveChanges();
        }

        public void DeleteAgendaVisitas(int id)
        {
            var entity = _appDbContext.AgendaVisitas.Find(id);
            if (entity != null)
            {
                _appDbContext.AgendaVisitas.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<AgendaVisitas> GetAgendaVisitasByDate(DateTime date)
        {
            var data = date.Date;

            return _appDbContext.AgendaVisitas
                .Where(av => av.DataAgendada >= data &&
                             av.DataAgendada < data.AddDays(1))
                .ToList();
        }

        public AgendaVisitas GetAgendaVisitasById(int id)
            => _appDbContext.AgendaVisitas.Find(id);
        
        public IEnumerable<AgendaVisitas> GetAllAgendaVisitas(int pagina, int tamanho)
            => _appDbContext.AgendaVisitas
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public IEnumerable<AgendaVisitas> GetNextAgendaVisitas(int qtd)
        {
            return _appDbContext.AgendaVisitas
                .Where(x => x.DataAgendada >= DateTime.Now)
                .OrderBy(x => x.DataAgendada)
                .Take(qtd)
                .ToList();
        }

        public void UpdateAgendaVisitas()
        {
            _appDbContext.SaveChanges();
        }
    }
}
