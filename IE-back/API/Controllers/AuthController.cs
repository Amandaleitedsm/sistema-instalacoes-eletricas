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

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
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
    }

    public record LoginDto(string Email, string Senha);
}
