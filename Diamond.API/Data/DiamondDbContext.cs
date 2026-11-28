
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

    public DbSet<Pedido> Pedidos { get; set; } = null!;

    public DbSet<PedidoDetalle> PedidoDetalles { get; set; } = null!;

    public DbSet<Venta> Ventas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relación entre receta y producto
        modelBuilder.Entity<RecetaDetalle>()
            .HasOne(r => r.Producto)
            .WithMany()
            .HasForeignKey(r => r.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación entre receta e insumo
        modelBuilder.Entity<RecetaDetalle>()
            .HasOne(r => r.Insumo)
            .WithMany()
            .HasForeignKey(r => r.IdInsumo)
            .OnDelete(DeleteBehavior.Restrict);

        // Evitar insumos duplicados en una receta
        modelBuilder.Entity<RecetaDetalle>()
            .HasIndex(r => new
            {
                r.IdProducto,
                r.IdInsumo
            })
            .IsUnique();

        // Relación entre pedido y detalle del pedido
        modelBuilder.Entity<PedidoDetalle>()
            .HasOne(d => d.Pedido)
            .WithMany()
            .HasForeignKey(d => d.IdPedido)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación entre producto y detalle del pedido
        modelBuilder.Entity<PedidoDetalle>()
            .HasOne(d => d.Producto)
            .WithMany()
            .HasForeignKey(d => d.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);

        // Evitar productos duplicados en un mismo pedido
        modelBuilder.Entity<PedidoDetalle>()
            .HasIndex(d => new
            {
                d.IdPedido,
                d.IdProducto
            })
            .IsUnique();

        // Relación entre venta y pedido
        modelBuilder.Entity<Venta>()
            .HasOne<Pedido>()
            .WithOne()
            .HasForeignKey<Venta>(v => v.IdPedido)
            .OnDelete(DeleteBehavior.Restrict);

        // Evitar ventas duplicadas de un mismo pedido
        modelBuilder.Entity<Venta>()
            .HasIndex(v => v.IdPedido)
            .IsUnique();
    }
}
