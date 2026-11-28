namespace Diamond.Models;

public class RegistrarPedidoDto
{
    public string? Observaciones { get; set; }

    public List<RegistrarPedidoDetalleDto> Detalles { get; set; }
        = new();
    public string NombreCliente { get; set; } = string.Empty;

    public string? TelefonoCliente { get; set; }

    public string? CorreoCliente { get; set; }
}