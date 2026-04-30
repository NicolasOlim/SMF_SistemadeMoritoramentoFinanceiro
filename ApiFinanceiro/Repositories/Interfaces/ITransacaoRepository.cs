using Shared;

namespace ApiFinanceiro.Repositories.Interfaces
{
    public interface ITransacaoRepository
    {
        Task<List<TransacaoData>> GetAll();
        Task<TransacaoData> GetById(int id);
        Task Add(TransacaoData transacao);
        Task Update(TransacaoData transacao);
        Task DeleteAll();
        Task Delete(int id);

    }
}
