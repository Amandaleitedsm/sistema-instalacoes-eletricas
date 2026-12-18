using Microsoft.AspNetCore.Mvc;
using Application.DTO.Create;
using Application.DTO.Update;
using Application.Interfaces.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogoServicosController : ControllerBase
    {
        private readonly ICatalogoServicosService _service;

        public CatalogoServicosController(ICatalogoServicosService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Adicionar([FromBody] CriarCatalogoServicosDTO dto)
        {
            try
            {
                await _service.Adicionar(dto);
                return StatusCode(201);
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

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarCatalogoServicosDTO dto)
        {
            try
            {
                await _service.Atualizar(id, dto);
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
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                await _service.Deletar(id);
                return NoContent();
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

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            try
            {
                var resultado = await _service.ObterPorId(id);
                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("descricao/{descricao}")]
        public async Task<IActionResult> ObterPorDescricao(string descricao)
        {
            try
            {
                var resultado = await _service.ObterPorDescricao(descricao);
                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("nivel-dificuldade/{nivelDificuldade}")]
        public IActionResult ObterPorNivelDificuldade(int nivelDificuldade, [FromQuery] int pagina = 1, [FromQuery] int tamanho = 10)
        {
            try
            {
                var resultados = _service.ObterPorNivelDificuldade(nivelDificuldade, pagina, tamanho);
                return Ok(resultados);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { mensagem = ex.Message });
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