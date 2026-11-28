namespace Diamond.Models;

public class RecetaProductoDto
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = "";

    public int Cantidad { get; set; }

    public string? ImagenUrl { get; set; }

    public string? ModoPreparacion { get; set; }

    public List<RecetaIngredienteDto> Ingredientes { get; set; }
        = new();
}