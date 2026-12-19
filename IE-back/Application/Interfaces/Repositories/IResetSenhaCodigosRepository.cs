using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IResetSenhaCodigosRepository
    {
        Task AdicionarAsync(ResetSenhaCodigos codigo);
        Task<ResetSenhaCodigos?> ObterUltimoAtivoPorUsuarioAsync(int usuarioId);
        Task InvalidarCodigosAnterioresAsync(int usuarioId);
        Task AtualizarAsync(ResetSenhaCodigos codigo);
    }
}