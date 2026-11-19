
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diamond.API.Models;

public class RecetaDetalle
{
    [Key]
    public int IdRecetaDetalle { get; set; }

    [Required]
    public int IdProducto { get; set; }

    [Required]
    public int IdInsumo { get; set; }

    [Column(TypeName = "decimal(12,3)")]
    public decimal CantidadNecesaria { get; set; }

    [ForeignKey(nameof(IdProducto))]
    public Producto Producto { get; set; } = null!;

    [ForeignKey(nameof(IdInsumo))]
    public Insumo Insumo { get; set; } = null!;
}
