using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IClientesRepository
    {
        void AddCliente(Clientes cliente);
        void UpdateCliente();
        void DeleteCliente(int id);
        Task<Clientes?> GetClienteById(int id);
        Clientes GetResumoClienteById(int id);
        IEnumerable<Clientes> GetClientesResumoByName(string name);
        IEnumerable<Clientes> GetClientesByOrigemContato(OrigemContatoEnum origemContato, int pagina, int tamanho);
        IEnumerable<Clientes> GetAllClientes(int pagina, int tamanho);
    }
}
