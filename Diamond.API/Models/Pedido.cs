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

    [MaxLength(500)]
    public string? Observaciones { get; set; }

    public DateTime? FechaRealizado { get; set; }

    public bool InventarioDescontado { get; set; }
        = false;
}