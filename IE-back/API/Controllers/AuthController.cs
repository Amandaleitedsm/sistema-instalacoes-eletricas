using Application.DTO.Auth;
using Application.Interfaces.Services;
using Infrastructure;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;
        private readonly IAuthService _authService;

        public AuthController(AppDbContext context, TokenService tokenService, IAuthService authService)
        {
            _context = context;
            _tokenService = tokenService;
            _authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            // Procura o usuário pelo email
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            // Valida se o usuário existe e se a senha confere (Assume-se BCrypt ou verificação simples para o exemplo)
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Senha, usuario.SenhaHash))
            {
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
            }

            // Gera o token JWT
            var token = _tokenService.GerarToken(usuario);

            return Ok(new
            {
                sucesso = true,
                token = token,
                usuario = new { usuario.Nome, usuario.Email, usuario.Role }
            });
        }

        [AllowAnonymous]
        [HttpPost("esqueci-senha")]
        public async Task<IActionResult> EsqueciSenha([FromBody] EsqueciSenhaDTO dto)
        {
            await _authService.SolicitarCodigoResetAsync(dto);
            return Ok(new { mensagem = "Se o e-mail estiver cadastrado, enviamos um código de recuperação." });
        }

        [AllowAnonymous]
        [HttpPost("validar-codigo")]
        public async Task<IActionResult> ValidarCodigo([FromBody] ValidarCodigoDTO dto)
        {
            var valido = await _authService.ValidarCodigoAsync(dto);
            if (!valido)
                return BadRequest(new { mensagem = "Código inválido ou expirado." });

            return Ok(new { valido = true });
        }

        [AllowAnonymous]
        [HttpPost("redefinir-senha")]
        public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaDTO dto)
        {
            try
            {
                await _authService.RedefinirSenhaAsync(dto);
                return Ok(new { mensagem = "Senha redefinida com sucesso." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
    public record LoginDto(string Email, string Senha);
}
