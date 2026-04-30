using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Models;

namespace GreenDriveApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Bateria> Baterias => Set<Bateria>();
    public DbSet<EstacaoCarga> EstacoesCarga => Set<EstacaoCarga>();
    public DbSet<RegistroTelemetria> RegistrosTelemetria => Set<RegistroTelemetria>();
    public DbSet<OrdemReciclagem> OrdensReciclagem => Set<OrdemReciclagem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RegistroTelemetria>()
            .HasOne(r => r.Bateria)
            .WithMany(b => b.Telemetrias)
            .HasForeignKey(r => r.BateriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrdemReciclagem>()
            .HasOne(o => o.Bateria)
            .WithMany(b => b.OrdensReciclagem)
            .HasForeignKey(o => o.BateriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrdemReciclagem>()
            .HasOne(o => o.Estacao)
            .WithMany(e => e.OrdensReciclagem)
            .HasForeignKey(o => o.EstacaoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrdemReciclagem>()
            .Property(o => o.CustoProcessamento)
            .HasColumnType("decimal(10,2)");
    }
}
