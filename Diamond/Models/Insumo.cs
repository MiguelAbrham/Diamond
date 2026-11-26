namespace Diamond.Models;

public class Insumo
{
    public int IdInsumo { get; set; }

    public string Nombre { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public string UnidadMedida { get; set; } = "";

    public decimal Existencia { get; set; }

    public decimal StockMinimo { get; set; }

    public bool Activo { get; set; } = true;
    // Estado actual del inventario
    public string EstadoStock
    {
        get
        {
            if (Existencia <= 0)
                return "Sin existencias";

            if (Existencia <= StockMinimo)
                return "Stock bajo";

            return "Stock suficiente";
        }
    }

    // Color según el estado del inventario
    public string ColorStock
    {
        get
        {
            if (Existencia <= 0)
                return "#B14438";

            if (Existencia <= StockMinimo)
                return "#C17B13";

            return "#39774B";
        }
    }
}