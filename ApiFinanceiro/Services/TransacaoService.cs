using ApiFinanceiro.DTOs; 
using ApiFinanceiro.Repositories.Interfaces;
using Shared;

namespace ApiFinanceiro.Services
{
    public class TransacaoService
    {
        public readonly ITransacaoRepository _repository;

        public TransacaoService(ITransacaoRepository repository)
        {
            _repository = repository;
        }

       
        public async Task<List<TransacaoDTO>> GetAll()
        {
            var transacoes = await _repository.GetAll();

            return transacoes.Select(t => new TransacaoDTO
            {
                Id = t.Id,
                Titulo = t.Titulo,
                Valor = t.Valor,
                Data = t.Data,
                Tipo = t.Tipo,
                Categoria = t.Categoria
            }).ToList();
        }

      
        public async Task<TransacaoDTO> GetById(int id)
        {
            var t = await _repository.GetById(id);
            if (t == null) return null;

            return new TransacaoDTO
            {
                Id = t.Id,
                Titulo = t.Titulo,
                Valor = t.Valor,
                Data = t.Data,
                Tipo = t.Tipo,
                Categoria = t.Categoria
            };
        }

       
        public async Task<TransacaoDTO> Add(TransacaoDTO dto)
        {
            var entidade = new TransacaoData
            {
                Titulo = dto.Titulo,
                Valor = dto.Valor,
                Data = dto.Data,
                Tipo = dto.Tipo,
                Categoria = dto.Categoria
            };

            await _repository.Add(entidade); 

            dto.Id = entidade.Id; 
            return dto;
        }

        public async Task Update(TransacaoDTO dto)
        {
            var entidade = new TransacaoData
            {
                Id = dto.Id,
                Titulo = dto.Titulo,
                Valor = dto.Valor,
                Data = dto.Data,
                Tipo = dto.Tipo,
                Categoria = dto.Categoria
            };

            await _repository.Update(entidade);
        }

        
        public async Task DeleteAll()
            => await _repository.DeleteAll();

        public async Task Delete(int id)
            => await _repository.Delete(id);
    }
}