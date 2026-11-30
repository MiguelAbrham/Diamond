
namespace Diamond.Models;

// Reporte general de la cafetería
public class ReporteGeneral
{
    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public decimal TotalIngresos { get; set; }

    public int TotalVentas { get; set; }

    public int TotalPedidos { get; set; }

    public int TotalProductosVendidos { get; set; }

    public int TotalInsumosStockBajo { get; set; }

    public decimal PromedioPorVenta { get; set; }

    public List<VentaPorDia> VentasPorDia { get; set; } = new();

    public List<VentaPorMetodo> VentasPorMetodo { get; set; } = new();

    public List<ProductoVendido> ProductosMasVendidos { get; set; } = new();

    public List<ActividadEmpleado> ActividadEmpleados { get; set; } = new();

    public List<InsumoStockBajo> InsumosStockBajo { get; set; } = new();
}

// Ventas realizadas por día
public class VentaPorDia
{
    public DateTime Fecha { get; set; }

    public int CantidadVentas { get; set; }

    public decimal TotalIngresos { get; set; }

    public string FechaTexto =>
        Fecha.ToString("dd/MM");

    public double IngresosGrafica =>
        (double)TotalIngresos;
}

// Ventas por método de pago
public class VentaPorMetodo
{
    public string MetodoPago { get; set; } = string.Empty;

    public int CantidadVentas { get; set; }

    public decimal TotalIngresos { get; set; }

    public decimal Porcentaje { get; set; }

    public string PorcentajeTexto =>
        $"{Porcentaje:0.##}%";

    public double IngresosGrafica =>
        (double)TotalIngresos;
}

// Productos más vendidos
public class ProductoVendido
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = string.Empty;

    public int CantidadVendida { get; set; }

    public decimal TotalIngresos { get; set; }
}

// Actividad de empleados
public class ActividadEmpleado
{
    public int? IdUsuario { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public int PedidosRegistrados { get; set; }

    public int PedidosPreparados { get; set; }

    public int VentasRealizadas { get; set; }

    public decimal TotalVentas { get; set; }

    public int TotalActividades =>
        PedidosRegistrados +
        PedidosPreparados +
        VentasRealizadas;
}

// Insumos con existencias bajas
public class InsumoStockBajo
{
    public int IdInsumo { get; set; }

    public string NombreInsumo { get; set; } = string.Empty;

    public string UnidadMedida { get; set; } = string.Empty;

    public decimal Existencia { get; set; }

    public decimal StockMinimo { get; set; }

    public decimal CantidadFaltante { get; set; }

    public string EstadoStock =>
        Existencia <= 0
            ? "Agotado"
            : "Stock bajo";

    public string ColorEstado =>
        Existencia <= 0
            ? "#C62828"
            : "#E65100";
}
