using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IEnderecosClientesRepository
    {
        void AddEnderecoCliente(EnderecosClientes enderecoCliente);
        void UpdateEnderecoCliente();
        void DeleteEnderecoCliente(int id);
        Task<EnderecosClientes> GetEnderecoClienteById(int id);
        IEnumerable<EnderecosClientes> GetAllEnderecosClientes(int pagina, int tamanho);
        IEnumerable<EnderecosClientes> GetEnderecosClientesByClienteId(int clienteId, int pagina, int tamanho);
        IEnumerable<EnderecosClientes> GetEnderecosClientesByCidade(string cidade, int pagina, int tamanho);
        IEnumerable<EnderecosClientes> GetEnderecosClientesByEstado(string estado, int pagina, int tamanho);

    }
}
