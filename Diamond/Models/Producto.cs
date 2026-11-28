
namespace Diamond.Models;

public class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public string Categoria { get; set; } = "";

    public decimal Precio { get; set; }

    public string? ImagenUrl { get; set; }

    public string? ModoPreparacion { get; set; }

    public bool Activo { get; set; } = true;
}
