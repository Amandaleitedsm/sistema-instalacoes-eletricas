using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Response.Resumo;
using Application.DTO.Update;
using Domain.Enums;

namespace Application.Interfaces.Services
{
    public interface IClientesService
    {
        void Adicionar(CriarClientesDTO dto);
        void Atualizar(int id, AtualizarClienteDTO dto);
        void Deletar(int id);
        Task<ResponseClientesDTO?> ObterPorId(int id);
        ResponseResumoClientesDTO ObterResumoPorId(int id);
        IEnumerable<ResponseResumoClientesDTO> ObterResumoPorNome(string name);
        IEnumerable<ResponseResumoClientesDTO> ObterPorOrigemContato(OrigemContatoEnum origemContato, int pagina, int tamanho);
        IEnumerable<ResponseResumoClientesDTO> ObterTodos(int pagina, int tamanho);
    }
}
