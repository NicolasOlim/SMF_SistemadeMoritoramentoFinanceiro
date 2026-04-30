using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ApiFinanceiro.Config;
using ApiFinanceiro.Repositories.Interfaces;
using Shared;
using ApiFinanceiro.Data;
using Microsoft.EntityFrameworkCore;


namespace ApiFinanceiro.Controllers
{
    [ApiController]
    [Route("api/v1/transacoes")]
    public class TransacaoController : ControllerBase
    {
        private readonly IOptionsSnapshot<ApiConfig> _config;
        private readonly AppDbContext _context;

        public TransacaoController(IOptionsSnapshot<ApiConfig> config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Receber(TransacaoData transacao)
        {
            try
            {

                if (transacao.Valor > _config.Value.ValorMax)
                {
                    return BadRequest($"O valor da transação não pode exceder {_config.Value.ValorMax}.");
                }

                _context.Add(transacao);
                await _context.SaveChangesAsync();
                return Ok(transacao);

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao processar a transação.");
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Listar()
        {
            try
            {
                var transacoes = await _context.Set<TransacaoData>().ToListAsync();
                return Ok(transacoes);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao listar as transações.");
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var transacao = await _context.Set<TransacaoData>().FindAsync(id);
                if (transacao == null)
                {
                    return NotFound($"Transação com ID {id} não encontrada.");
                }

                return Ok(transacao);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao buscar a transação.");

            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put(int id, [FromBody] TransacaoData sensor)
        {
            if (id != sensor.Id)
            {
                return BadRequest("ID da transação não corresponde ao ID do corpo da requisição.");
            }

            var transacaoExistente = await _context.Set<TransacaoData>().FindAsync(id);
            if (transacaoExistente == null)
            {
                return NotFound($"Transação com ID {id} não encontrada.");
            }

            try
            {
                _context.Update(sensor);
                await _context.SaveChangesAsync();
                return Ok(sensor);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro");
            }
        }

        [HttpDelete("todos")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAll()
        {
            try
            {
                await _context.Set<TransacaoData>().ExecuteDeleteAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao deletar as transações.");
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var transacao = await _context.Set<TransacaoData>().FindAsync(id);
                if (transacao == null)
                {
                    return NotFound($"Transação com ID {id} não encontrada.");
                }
                _context.Remove(transacao);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao deletar a transação.");
            }

        }
    }
}
