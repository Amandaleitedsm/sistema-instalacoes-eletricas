using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class EnderecosClientesRepository : IEnderecosClientesRepository
    {
        private readonly AppDbContext _appDbContext;

        public EnderecosClientesRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddEnderecoCliente(EnderecosClientes enderecoCliente)
        {
            _appDbContext.EnderecosClientes.Add(enderecoCliente);
            _appDbContext.SaveChanges();
        }

        public void DeleteEnderecoCliente(int id)
        {
            var entity = _appDbContext.EnderecosClientes.Find(id);
            if (entity != null)
            {
                _appDbContext.EnderecosClientes.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<EnderecosClientes> GetAllEnderecosClientes(int pagina, int tamanho)
            => _appDbContext.EnderecosClientes
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();

        public async Task<EnderecosClientes> GetEnderecoClienteById(int id)
            => await _appDbContext.EnderecosClientes
            .Include(ec => ec.Cliente)
            .FirstOrDefaultAsync(ec => ec.IdEndereco == id);
        
        public IEnumerable<EnderecosClientes> GetEnderecosClientesByCidade(string cidade, int pagina, int tamanho)
            => _appDbContext.EnderecosClientes
            .Where(e => e.Cidade == cidade)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public IEnumerable<EnderecosClientes> GetEnderecosClientesByClienteId(int clienteId, int pagina, int tamanho)
            => _appDbContext.EnderecosClientes
            .Where(e => e.IdCliente == clienteId)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public IEnumerable<EnderecosClientes> GetEnderecosClientesByEstado(string estado, int pagina, int tamanho)
            => _appDbContext.EnderecosClientes
            .Where(e => e.Estado == estado)
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        
        public void UpdateEnderecoCliente()
        {
            _appDbContext.SaveChanges();
        }
    }
}
