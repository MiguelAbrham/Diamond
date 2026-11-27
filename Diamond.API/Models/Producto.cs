
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diamond.API.Models;

public class Producto
{
    [Key]
    public int IdProducto { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = "";

    [MaxLength(500)]
    public string Descripcion { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string Categoria { get; set; } = "";
    [MaxLength(3000)]
    public string? ModoPreparacion { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Precio { get; set; }

    public string? ImagenUrl { get; set; }

    public bool Activo { get; set; } = true;
}
