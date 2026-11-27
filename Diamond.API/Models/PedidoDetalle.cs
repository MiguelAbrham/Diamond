using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diamond.API.Models;

public class PedidoDetalle
{
    [Key]
    public int IdPedidoDetalle { get; set; }

    [Required]
    public int IdPedido { get; set; }

    [Required]
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioUnitario { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Subtotal { get; set; }

    // Relaciones
    public Pedido Pedido { get; set; } = null!;

    public Producto Producto { get; set; } = null!;
}