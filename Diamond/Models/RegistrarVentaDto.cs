namespace Diamond.Models;

public class RegistrarVentaDto
{
    public int IdPedido { get; set; }

    public string MetodoPago { get; set; } = string.Empty;

    public decimal MontoRecibido { get; set; }
}