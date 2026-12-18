using Microsoft.AspNetCore.Mvc;
using Application.DTO.Create;
using Application.DTO.Update;
using Application.Interfaces.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustosAdicionaisController : ControllerBase
    {
        private readonly ICustosAdicionaisService _service;

        public CustosAdicionaisController(ICustosAdicionaisService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Adicionar([FromBody] CriarCustosAdicionaisDTO dto)
        {
            try
            {
                _service.Adicionar(dto);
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

        [HttpPut("{id}/orcamento")]
        public IActionResult Atualizar(int id, [FromBody] AtualizarCustosAdicionaisDTO dto)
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

        [HttpGet("orcamento/{orcamentoId}")]
        public IActionResult ObterPorOrcamentoId(int orcamentoId)
        {
            try
            {
                var resultado = _service.ObterPorOrcamentoId(orcamentoId);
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