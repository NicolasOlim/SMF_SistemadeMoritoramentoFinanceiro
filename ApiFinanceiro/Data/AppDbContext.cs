using Microsoft.EntityFrameworkCore;
using Shared;

namespace ApiFinanceiro.Data
{
    public class AppDbContext: DbContext
    {

        public DbSet<TransacaoData> Transacoes { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    }
}
