using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ClientesRepository : IClientesRepository
    {
        private readonly AppDbContext _appDbContext;

        public ClientesRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddCliente(Clientes cliente)
        {
            _appDbContext.Clientes.Add(cliente);
            _appDbContext.SaveChanges();
        }

        public void DeleteCliente(int id)
        {
            var entity = _appDbContext.Clientes.Find(id);
            if (entity != null)
            {
                _appDbContext.Clientes.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<Clientes> GetAllClientes(int pagina, int tamanho)
            => _appDbContext.Clientes
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public async Task<Clientes?> GetClienteById(int id)
            => await _appDbContext.Clientes
            .Include(c => c.Enderecos)
            .Include(c => c.Orcamentos)
            .Include(c => c.AgendaVisitas)
            .FirstOrDefaultAsync(c => c.IdCliente == id);

        public IEnumerable<Clientes> GetClientesResumoByName(string name)
            => _appDbContext.Clientes
            .Where(c => c.NomeCompleto.ToLower().Contains(name.ToLower()))
            .ToList();

        public IEnumerable<Clientes> GetClientesByOrigemContato(OrigemContatoEnum origemContato, int pagina, int tamanho)
            => _appDbContext.Clientes
            .Where(c => c.OrigemContato == origemContato)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public Clientes GetResumoClienteById(int id)
        => _appDbContext.Clientes.Find(id);

        public void UpdateCliente()
        {
            _appDbContext.SaveChanges();
        }
    }
}
