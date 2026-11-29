using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diamond.API.Models;

public class Pedido
{
    [Key]
    public int IdPedido { get; set; }

    public DateTime FechaPedido { get; set; }
        = DateTime.UtcNow;

    [Required]
    [MaxLength(30)]
    public string Estado { get; set; } = "Pendiente";

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [MaxLength(100)]
    public string? NombreCliente { get; set; }

    [MaxLength(20)]
    public string? TelefonoCliente { get; set; }

    [MaxLength(150)]
    public string? CorreoCliente { get; set; }

    [MaxLength(500)]
    public string? Observaciones { get; set; }

    public DateTime? FechaRealizado { get; set; }

    public bool InventarioDescontado { get; set; }
        = false;

    // ==========================================
    // AUDITORÍA DE EMPLEADOS
    // ==========================================

    // Empleado que registró el pedido
    public int? IdUsuarioRegistro { get; set; }

    // Empleado que finalizó la preparación
    public int? IdUsuarioPreparacion { get; set; }

    // Nombre del empleado que registró el pedido
    [NotMapped]
    public string? NombreUsuarioRegistro { get; set; }

    // Nombre del empleado que preparó el pedido
    [NotMapped]
    public string? NombreUsuarioPreparacion { get; set; }
}