namespace Diamond.Models;

public class RecetaIngredienteDto
{
    public int IdInsumo { get; set; }

    public string NombreInsumo { get; set; } = "";

    public string UnidadMedida { get; set; } = "";

    public decimal CantidadPorUnidad { get; set; }

    public decimal CantidadTotal { get; set; }
}