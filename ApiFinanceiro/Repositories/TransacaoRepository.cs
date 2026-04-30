using ApiFinanceiro.Data;
using ApiFinanceiro.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace ApiFinanceiro.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {

        private readonly AppDbContext _context;
        public TransacaoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<TransacaoData>> GetAll()
            => await _context.Transacoes.ToListAsync();

        public async Task<TransacaoData> GetById(int id)
            => await _context.Transacoes.FindAsync(id);

        public async Task Add(TransacaoData transacao)
        {
            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();
        }

        public async Task Update(TransacaoData transacao)
        {
            var existingTransacao = await _context.Transacoes.FindAsync(transacao.Id);

            if (existingTransacao != null)
            {
                _context.Entry(existingTransacao).CurrentValues.SetValues(transacao);

                await _context.SaveChangesAsync();

            }
            else
            {
                throw new Exception($"Transação com ID {transacao.Id} não encontrada.");
            }
        }

        public async Task DeleteAll()
        {
            await _context.Transacoes.ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
        }


        public async Task Delete(int id)
        {
            var transacao = await _context.Transacoes.FindAsync(id);
            if (transacao != null)
            {
                _context.Transacoes.Remove(transacao);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception($"Transação com ID {id} não encontrada.");
            }

        }
    }
}
