
using Diamond.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Data;

public class DiamondDbContext : DbContext
{
    public DiamondDbContext(
        DbContextOptions<DiamondDbContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; } = null!;

    public DbSet<Insumo> Insumos { get; set; } = null!;

    public DbSet<RecetaDetalle> RecetaDetalles { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RecetaDetalle>()
            .HasOne(r => r.Producto)
            .WithMany()
            .HasForeignKey(r => r.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecetaDetalle>()
            .HasOne(r => r.Insumo)
            .WithMany()
            .HasForeignKey(r => r.IdInsumo)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecetaDetalle>()
            .HasIndex(r => new
            {
                r.IdProducto,
                r.IdInsumo
            })
            .IsUnique();
    }
}
