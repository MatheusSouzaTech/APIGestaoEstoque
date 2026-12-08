using Microsoft.EntityFrameworkCore;
using Models.Models;

public class AppDbContext : _MyBaseContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public virtual DbSet<Produtos> Produtos { get; set; }
    public virtual DbSet<Usuarios> Usuarios { get; set; }
    public virtual DbSet<HistoricoMovimentacoes> HistoricoMovimentacoes { get; set; }

}

