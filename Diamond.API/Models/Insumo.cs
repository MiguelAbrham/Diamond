
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diamond.API.Models;

public class Insumo
{
    [Key]
    public int IdInsumo { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = "";

    [MaxLength(500)]
    public string Descripcion { get; set; } = "";

    [Required]
    [MaxLength(20)]
    public string UnidadMedida { get; set; } = "";

    [Column(TypeName = "decimal(12,3)")]
    public decimal Existencia { get; set; }

    [Column(TypeName = "decimal(12,3)")]
    public decimal StockMinimo { get; set; }

    public bool Activo { get; set; } = true;
}
