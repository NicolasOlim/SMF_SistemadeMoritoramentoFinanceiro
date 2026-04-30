using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ApiFinanceiro.Config;
using ApiFinanceiro.DTOs;      
using ApiFinanceiro.Services;  

namespace ApiFinanceiro.Controllers
{
    [ApiController]
    [Route("api/v1/transacoes")]
    public class TransacaoController : ControllerBase
    {
        private readonly IOptionsSnapshot<ApiConfig> _config;
        private readonly TransacaoService _service; 

        public TransacaoController(IOptionsSnapshot<ApiConfig> config, TransacaoService service)
        {
            _config = config;
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Receber([FromBody] TransacaoDTO transacaoDto)
        {
            try
            {
                if (transacaoDto.Valor > _config.Value.ValorMax)
                {
                    return BadRequest($"O valor da transação não pode exceder {_config.Value.ValorMax}.");
                }

              
                var transacaoCriada = await _service.Add(transacaoDto);

                return Ok(transacaoCriada);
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
                
                var transacoes = await _service.GetAll();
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
               
                var transacao = await _service.GetById(id);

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
        public async Task<IActionResult> Put(int id, [FromBody] TransacaoDTO transacaoDto)
        {
            if (id != transacaoDto.Id)
            {
                return BadRequest("ID da transação não corresponde ao ID do corpo da requisição.");
            }

            try
            {
               
                var transacaoExistente = await _service.GetById(id);
                if (transacaoExistente == null)
                {
                    return NotFound($"Transação com ID {id} não encontrada.");
                }

               
                await _service.Update(transacaoDto);

                return Ok(transacaoDto);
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
                await _service.DeleteAll();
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
                var transacao = await _service.GetById(id);
                if (transacao == null)
                {
                    return NotFound($"Transação com ID {id} não encontrada.");
                }

                await _service.Delete(id);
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