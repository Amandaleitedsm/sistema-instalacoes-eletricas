using Application.DTO.Auth;

namespace Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task SolicitarCodigoResetAsync(EsqueciSenhaDTO dto);
        Task<bool> ValidarCodigoAsync(ValidarCodigoDTO dto);
        Task RedefinirSenhaAsync(RedefinirSenhaDTO dto);
    }
}