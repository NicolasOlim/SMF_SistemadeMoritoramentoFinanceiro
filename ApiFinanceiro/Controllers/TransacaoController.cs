using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ApiFinanceiro.Config;
using ApiFinanceiro.DTOs;
using ApiFinanceiro.Services;

namespace ApiFinanceiro.Controllers
{
    /// <summary>
    /// Gerencia as suas transações financeiras.
    /// </summary>
    /// <remarks>
    /// Aqui você pode registrar novas receitas ou despesas, consultar o seu histórico completo, 
    /// e fazer alterações ou exclusões de registros quando necessário.
    /// </remarks>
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

        /// <summary>
        /// Registra uma nova transação financeira (receita ou despesa).
        /// </summary>
        /// <remarks>
        /// O sistema verifica automaticamente se o valor informado está dentro do limite máximo permitido nas configurações antes de salvar.
        /// </remarks>
        /// <param name="transacaoDto">Os dados da nova transação (ex: título, valor, data).</param>
        /// <returns>Retorna os dados da transação que acabou de ser salva, incluindo o seu número de identificação (ID).</returns>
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

        /// <summary>
        /// Mostra o histórico completo de transações.
        /// </summary>
        /// <remarks>
        /// Traz uma lista com todas as transações financeiras que já foram registradas no sistema até o momento.
        /// </remarks>
        /// <returns>Uma lista contendo todas as transações.</returns>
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

        /// <summary>
        /// Busca os detalhes de uma única transação.
        /// </summary>
        /// <remarks>
        /// Utilize esta opção quando precisar ver as informações de apenas um registro específico, informando o seu número de identificação.
        /// </remarks>
        /// <param name="id">O número de identificação (ID) da transação.</param>
        /// <returns>As informações detalhadas da transação solicitada.</returns>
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

        /// <summary>
        /// Altera as informações de uma transação que já existe.
        /// </summary>
        /// <remarks>
        /// É útil para corrigir valores, categorias ou datas de um registro feito anteriormente. 
        /// Certifique-se de enviar as informações completas da transação com as devidas correções.
        /// </remarks>
        /// <param name="id">O número de identificação (ID) da transação que será corrigida.</param>
        /// <param name="transacaoDto">As novas informações que vão substituir os dados antigos.</param>
        /// <returns>A transação com os dados atualizados.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put(int id, [FromBody] TransacaoDTO transacaoDto)
        {
            if (id != transacaoDto.Id)
            {
                return BadRequest("O ID informado não corresponde à transação que está tentando alterar.");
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
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao atualizar a transação.");
            }
        }

        /// <summary>
        /// Limpa todo o histórico de transações.
        /// </summary>
        /// <remarks>
        /// ATENÇÃO: Esta ação apagará permanentemente todas as transações financeiras salvas no sistema de uma só vez. Use com cuidado.
        /// </remarks>
        /// <returns>Apenas a confirmação visual de que tudo foi apagado com sucesso.</returns>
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
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao tentar limpar as transações.");
            }
        }

        /// <summary>
        /// Apaga uma transação específica.
        /// </summary>
        /// <remarks>
        /// Remove permanentemente um único registro financeiro. Basta informar o número de identificação (ID) dele.
        /// </remarks>
        /// <param name="id">O número de identificação (ID) da transação a ser apagada.</param>
        /// <returns>Apenas a confirmação de que a transação foi removida com sucesso.</returns>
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
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro ao tentar apagar a transação.");
            }
        }
    }
}