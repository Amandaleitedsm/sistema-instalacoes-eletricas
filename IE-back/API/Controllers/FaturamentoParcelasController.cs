using Microsoft.AspNetCore.Mvc;
using Application.DTO.Create;
using Application.DTO.Update;
using Application.Interfaces.Services;
using Domain.Enums;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FaturamentoParcelasController : ControllerBase
    {
        private readonly IFaturamentoParcelasService _service;

        public FaturamentoParcelasController(IFaturamentoParcelasService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Adicionar([FromBody] CriarFaturamentoParcelasDTO dto)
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

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] AtualizarFaturamentoParcelasDTO dto)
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

        [HttpGet("faturamento/{faturamentoId}")]
        public IActionResult ObterPorFaturamentoId(int faturamentoId, [FromQuery] int pagina = 1, [FromQuery] int tamanho = 10)
        {
            try
            {
                var resultados = _service.ObterPorFaturamentoId(faturamentoId, pagina, tamanho);
                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("status/{status}")]
        public IActionResult ObterPorStatus(StatusPagamentoParcelaEnum status, [FromQuery] int pagina = 1, [FromQuery] int tamanho = 10)
        {
            try
            {
                var resultados = _service.ObterPorStatus(status, pagina, tamanho);
                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }

        [HttpGet("data/{ano}/{mes}")]
        public IActionResult ObterTodos(int pagina = 1, int tamanho = 10)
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
        [HttpGet]
        public async Task<IActionResult> ObterPorPagasMesAno([FromQuery] int ano, [FromQuery] int mes)
        {
            try
            {
                var resultados = await _service.ObterPagasPorMesAno(ano, mes);
                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor.", detalhe = ex.Message });
            }
        }
    }
}