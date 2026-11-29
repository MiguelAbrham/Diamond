using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diamond.API.Models;

public class Venta
{
    [Key]
    public int IdVenta { get; set; }

    [Required]
    public int IdPedido { get; set; }

    public DateTime FechaVenta { get; set; }
        = DateTime.UtcNow;

    [Required]
    [MaxLength(30)]
    public string MetodoPago { get; set; }
        = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal MontoRecibido { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Cambio { get; set; }

    // ==========================================
    // AUDITORÍA DE EMPLEADOS
    // ==========================================

    // Empleado que registró la venta
    public int? IdUsuarioVenta { get; set; }

    // Nombre del empleado que registró la venta
    [NotMapped]
    public string? NombreUsuarioVenta { get; set; }
}