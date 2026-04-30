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

        public async Task<List<TransacaoData>> GetAll()
            => await _repository.GetAll();

        public async Task<TransacaoData> GetById(int id)
            => await _repository.GetById(id);

        public async Task Add(TransacaoData transacao)
            => await _repository.Add(transacao);

        public async Task Update(TransacaoData transacao)
            => await _repository.Update(transacao);
        public async Task DeleteAll()
            => await _repository.DeleteAll();
        public async Task Delete(int id)
            => await _repository.Delete(id);

    }
}
