namespace Diamond.Models;

public class Pedido
{
    public int IdPedido { get; set; }

    public DateTime FechaPedido { get; set; }

    public string Estado { get; set; } = "Pendiente";

    public decimal Total { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaRealizado { get; set; }

    public bool InventarioDescontado { get; set; }
    public string? NombreCliente { get; set; }

    public string? TelefonoCliente { get; set; }

    public string? CorreoCliente { get; set; }
}