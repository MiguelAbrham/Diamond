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
    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [MaxLength(100)]
    public string NombreCliente { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? TelefonoCliente { get; set; }

    [MaxLength(150)]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    public string? CorreoCliente { get; set; }
}