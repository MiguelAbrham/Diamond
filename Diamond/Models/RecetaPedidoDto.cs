namespace Diamond.Models;

public class RecetaPedidoDto
{
    public int IdPedido { get; set; }

    public string Estado { get; set; } = "";

    public string? Observaciones { get; set; }

    public List<RecetaProductoDto> Productos { get; set; }
        = new();
}