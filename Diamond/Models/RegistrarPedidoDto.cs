namespace Diamond.Models;

public class RegistrarPedidoDto
{
    public string? Observaciones { get; set; }

    public List<RegistrarPedidoDetalleDto> Detalles { get; set; }
        = new();
}