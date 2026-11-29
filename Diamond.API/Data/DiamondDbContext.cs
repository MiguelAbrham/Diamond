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

    // Modulo de usuarios

    public DbSet<Usuario> Usuarios { get; set; } = null!;

    public DbSet<Rol> Roles { get; set; } = null!;

    public DbSet<UsuarioRol> UsuarioRoles { get; set; } = null!;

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

        // ==========================================
        // CONFIGURACIÓN DEL MÓDULO DE USUARIOS
        // ==========================================

        // Evitar nombres de usuario duplicados
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.NombreUsuario)
            .IsUnique();

        // Evitar nombres de roles duplicados
        modelBuilder.Entity<Rol>()
            .HasIndex(r => r.Nombre)
            .IsUnique();

        // Clave primaria compuesta de UsuarioRol
        modelBuilder.Entity<UsuarioRol>()
            .HasKey(ur => new
            {
                ur.IdUsuario,
                ur.IdRol
            });

        // Relación entre UsuarioRol y Usuario
        modelBuilder.Entity<UsuarioRol>()
            .HasOne(ur => ur.Usuario)
            .WithMany(u => u.UsuarioRoles)
            .HasForeignKey(ur => ur.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación entre UsuarioRol y Rol
        modelBuilder.Entity<UsuarioRol>()
            .HasOne(ur => ur.Rol)
            .WithMany(r => r.UsuarioRoles)
            .HasForeignKey(ur => ur.IdRol)
            .OnDelete(DeleteBehavior.Restrict);

        // Roles iniciales del sistema
        modelBuilder.Entity<Rol>().HasData(
            new Rol
            {
                IdRol = 1,
                Nombre = "Administrador",
                Descripcion = "Acceso completo al sistema.",
                Activo = true
            },
            new Rol
            {
                IdRol = 2,
                Nombre = "Mesero",
                Descripcion = "Registro y envio de pedidos a cocina.",
                Activo = true
            },
            new Rol
            {
                IdRol = 3,
                Nombre = "Cocinero",
                Descripcion = "Consulta y preparacion de pedidos.",
                Activo = true
            },
            new Rol
            {
                IdRol = 4,
                Nombre = "Cajero",
                Descripcion = "Registro de ventas y cobro de pedidos.",
                Activo = true
            }
        );

        // ==========================================
        // CONFIGURACIÓN DE AUDITORÍA DE EMPLEADOS
        // ==========================================

        // Empleado que registró el pedido
        modelBuilder.Entity<Pedido>()
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(p => p.IdUsuarioRegistro)
            .OnDelete(DeleteBehavior.Restrict);

        // Empleado que finalizó la preparación
        modelBuilder.Entity<Pedido>()
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(p => p.IdUsuarioPreparacion)
            .OnDelete(DeleteBehavior.Restrict);

        // Empleado que registró la venta
        modelBuilder.Entity<Venta>()
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(v => v.IdUsuarioVenta)
            .OnDelete(DeleteBehavior.Restrict);
    }
}