using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class RegistrarPedidoDto
{
    [MaxLength(500)]
    public string? Observaciones { get; set; }

    [Required]
    [MinLength(1)]
    public List<RegistrarPedidoDetalleDto> Detalles { get; set; }
        = new();
}