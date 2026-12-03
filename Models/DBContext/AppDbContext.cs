using Microsoft.EntityFrameworkCore;
using Models.Models;

namespace Models.DBContext
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Produtos> Produtos { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<HistoricoMovimentacoes> HistoricoMovimentacoes { get; set; }

    }
}
