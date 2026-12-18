using Application.DTO.Create;
using Application.DTO.Update;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AgendaVisitasController : ControllerBase
    {
        private readonly IAgendaVisitasService _service;

        public AgendaVisitasController(IAgendaVisitasService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Adicionar([FromBody] CriarAgendaVisitasDTO dto)
        {
            try
            {
                await _service.Adicionar(dto);
                return StatusCode(201);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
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
        public IActionResult Atualizar(int id, [FromBody] AtualizarAgendaVisitasDTO dto)
        {
            try
            {
                _service.Atualizar(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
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
        public IActionResult Deletar(int id)
        {
            try
            {
                _service.Deletar(id);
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
        public IActionResult ObterPorId(int id)
        {
            try
            {
                var resultado = _service.ObterPorId(id);
                if (resultado == null)
                    return NotFound(new { mensagem = "Registro não encontrado." });

                return Ok(resultado);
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

        [HttpGet("proximas-visitas/{id}")]
        public IActionResult ObterProximas(int qtd)
        {
            try
            {
                var resultado = _service.ObterProximas(qtd);
                if (resultado == null)
                    return NotFound(new { mensagem = "Registro não encontrado." });

                return Ok(resultado);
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

        [HttpGet("data/{date}")]
        public IActionResult ObterPorData(DateTime date)
        {
            try
            {
                var resultados = _service.ObterPorData(date);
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