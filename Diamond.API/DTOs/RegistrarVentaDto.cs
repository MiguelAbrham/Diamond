
using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class RegistrarVentaDto
{
    [Range(1, int.MaxValue,
        ErrorMessage = "El pedido no es válido.")]
    public int IdPedido { get; set; }

    [Required(ErrorMessage = "El método de pago es obligatorio.")]
    [MaxLength(30)]
    public string MetodoPago { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "99999999.99",
        ErrorMessage = "El monto recibido no es válido.")]
    public decimal? MontoRecibido { get; set; }
}
