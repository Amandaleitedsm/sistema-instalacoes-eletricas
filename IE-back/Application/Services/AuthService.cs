using System.Security.Cryptography;
using System.Text;
using Application.DTO.Auth;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuariosRepository _usuariosRepository;
        private readonly IResetSenhaCodigosRepository _resetRepository;

        public AuthService(
            IUsuariosRepository usuariosRepository,
            IResetSenhaCodigosRepository resetRepository)
        {
            _usuariosRepository = usuariosRepository;
            _resetRepository = resetRepository;
        }

        public async Task SolicitarCodigoResetAsync(EsqueciSenhaDTO dto)
        {
            var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
            var usuario = _usuariosRepository.GetUsuarioByEmail(emailNormalizado);
            if (usuario is null)
                return;

            await _resetRepository.InvalidarCodigosAnterioresAsync(usuario.IdUsuario);

            var codigo = RandomNumberGenerator.GetInt32(100000, 999999).ToString("D6");
            var codigoHash = HashCodigo(codigo);

            var registro = new ResetSenhaCodigos(
                usuarioId: usuario.IdUsuario,
                codigoHash: codigoHash,
                minutosValidade: 15,
                maxTentativas: 5);

            await _resetRepository.AdicionarAsync(registro);

            // Em dev: loga no console. Quando quiser envio real, plugue um IEmailService (SMTP/Resend/Mailtrap).
            Console.WriteLine($"[DEV] Código de recuperação para {usuario.Email}: {codigo}");
        }

        public async Task<bool> ValidarCodigoAsync(ValidarCodigoDTO dto)
        {
            var registro = await ObterRegistroValidadoAsync(dto.Email, dto.Codigo);
            return registro is not null;
        }

        public async Task RedefinirSenhaAsync(RedefinirSenhaDTO dto)
        {
            if (!DataValidation.SenhaValida(dto.NovaSenha))
                throw new ArgumentException("A nova senha não atende aos critérios de segurança.");

            var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
            var usuario = _usuariosRepository.GetUsuarioByEmail(emailNormalizado)
                ?? throw new InvalidOperationException("Solicitação inválida.");

            var registro = await ObterRegistroValidadoAsync(emailNormalizado, dto.Codigo)
                ?? throw new UnauthorizedAccessException("Código inválido ou expirado.");

            var novaSenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
            usuario.AtualizarSenha(novaSenhaHash);
            registro.MarcarComoUsado();

            _usuariosRepository.UpdateUser();
            await _resetRepository.AtualizarAsync(registro);
        }

        private async Task<ResetSenhaCodigos?> ObterRegistroValidadoAsync(string email, string codigo)
        {
            var emailNormalizado = email.Trim().ToLowerInvariant();
            var usuario = _usuariosRepository.GetUsuarioByEmail(emailNormalizado);
            if (usuario is null)
                return null;

            var registro = await _resetRepository.ObterUltimoAtivoPorUsuarioAsync(usuario.IdUsuario);
            if (registro is null || !registro.EstaValido(DateTime.UtcNow))
                return null;

            var hashInformado = HashCodigo(codigo.Trim());
            var confere = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(registro.CodigoHash),
                Encoding.UTF8.GetBytes(hashInformado));

            if (!confere)
            {
                registro.RegistrarTentativaInvalida();
                await _resetRepository.AtualizarAsync(registro);
                return null;
            }

            return registro;
        }

        private static string HashCodigo(string codigo)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(codigo));
            return Convert.ToHexString(bytes);
        }
    }
}