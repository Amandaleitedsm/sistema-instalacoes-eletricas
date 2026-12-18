using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;

namespace Application.Interfaces.Services
{
    public interface IEnderecosClientesService
    {
        Task Adicionar(CriarEnderecosClientesDTO dto);
        Task Atualizar(int id, AtualizarEnderecosClientes dto);
        Task Deletar(int id);
        Task<ResponseEnderecosClientesDTO> ObterPorId(int id);
        IEnumerable<ResponseEnderecosClientesDTO> ObterTodos(int pagina, int tamanho);
        Task<IEnumerable<ResponseEnderecosClientesDTO>> ObterPorCliente(int clienteId, int pagina, int tamanho);
        IEnumerable<ResponseEnderecosClientesDTO> ObterPorCidade(string cidade, int pagina, int tamanho);
        IEnumerable<ResponseEnderecosClientesDTO> ObterPorEstado(string estado, int pagina, int tamanho);
    }
}
