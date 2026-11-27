namespace Diamond.Models;

public class RecetaDetalle
{
    public int IdRecetaDetalle { get; set; }

    public int IdProducto { get; set; }

    public int IdInsumo { get; set; }

    public decimal CantidadNecesaria { get; set; }

    public Insumo? Insumo { get; set; }
}