using Microsoft.EntityFrameworkCore;
using Models.Models;

public class AppDbContext : _MyBaseContext
{
    public AppDbContext(DbContextOptions<_MyBaseContext> options, string connectionString) : base(options, connectionString)
    {
    }

    public virtual DbSet<Produtos> Produtos { get; set; }
    public virtual DbSet<Usuarios> Usuarios { get; set; }
    public virtual DbSet<HistoricoMovimentacoes> HistoricoMovimentacoes { get; set; }

}

