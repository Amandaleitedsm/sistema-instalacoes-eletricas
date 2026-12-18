using Microsoft.AspNetCore.Mvc;
using Application.DTO.Create;
using Application.DTO.Update;
using Application.Interfaces.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogoMateriaisController : ControllerBase
    {
        private readonly ICatalogoMateriaisService _service;
        private readonly IWebHostEnvironment _env; 

        public CatalogoMateriaisController(ICatalogoMateriaisService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Adicionar([FromForm] CriarCatalogoMateriaisDTO dto)
        {
            try
            {
                await _service.Adicionar(dto, _env.WebRootPath);

                return StatusCode(201, "Material cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromForm] AtualizarCatalogoMateriaisDTO dto)
        {
            try
            {
                await _service.Atualizar(id, dto, _env.WebRootPath);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Delete(id);
                return NoContent();
            }
            catch (Exception ex) when (ex.Message.Contains("não encontrado", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            try
            {
                var resultado = await _service.ObterPorId(id);
                if (resultado == null)
                    return NotFound(new { mensagem = "Registro não encontrado." });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("nome/{name}")]
        public IActionResult ObterPorNome(string name)
        {
            try
            {
                var resultado = _service.ObterPorNome(name);
                if (resultado == null)
                    return NotFound(new { mensagem = "Registro não encontrado." });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("categoria/{idCategoria}")]
        public IActionResult ObterPorCategoria(int idCategoria, [FromQuery] int pagina = 1, [FromQuery] int tamanho = 10)
        {
            try
            {
                var resultados = _service.ObterPorCategoria(idCategoria, pagina, tamanho);
                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult ObterTodos([FromQuery] int pagina = 1, [FromQuery] int tamanho = 10)
        {
            try
            {
                var resultados = _service.ObterTodos(pagina, tamanho);
                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }
    }
}