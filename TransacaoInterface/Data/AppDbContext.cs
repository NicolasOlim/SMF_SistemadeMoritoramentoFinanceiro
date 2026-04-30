using Microsoft.EntityFrameworkCore;
using Shared;

namespace TransacaoInterface.Data
{
    internal class AppDbContext : DbContext
    {

        public DbSet<TransacaoData> Transacoes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
             optionsBuilder.UseSqlite("Data Source=app.db");
        }

    }
}
