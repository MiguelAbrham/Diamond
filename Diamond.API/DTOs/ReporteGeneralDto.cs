
namespace Diamond.API.DTOs;

// Reporte general de la cafetería
public class ReporteGeneralDto
{
    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public decimal TotalIngresos { get; set; }

    public int TotalVentas { get; set; }

    public int TotalPedidos { get; set; }

    public int TotalProductosVendidos { get; set; }

    public int TotalInsumosStockBajo { get; set; }

    public decimal PromedioPorVenta { get; set; }

    public List<VentaPorDiaDto> VentasPorDia { get; set; } = new();

    public List<VentaPorMetodoDto> VentasPorMetodo { get; set; } = new();

    public List<ProductoVendidoDto> ProductosMasVendidos { get; set; } = new();

    public List<ActividadEmpleadoDto> ActividadEmpleados { get; set; } = new();

    public List<InsumoStockBajoDto> InsumosStockBajo { get; set; } = new();
}

// Ventas realizadas por día
public class VentaPorDiaDto
{
    public DateTime Fecha { get; set; }

    public int CantidadVentas { get; set; }

    public decimal TotalIngresos { get; set; }
}

// Ventas por método de pago
public class VentaPorMetodoDto
{
    public string MetodoPago { get; set; } = string.Empty;

    public int CantidadVentas { get; set; }

    public decimal TotalIngresos { get; set; }

    public decimal Porcentaje { get; set; }
}

// Productos más vendidos
public class ProductoVendidoDto
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = string.Empty;

    public int CantidadVendida { get; set; }

    public decimal TotalIngresos { get; set; }
}

// Actividad de los empleados
public class ActividadEmpleadoDto
{
    public int? IdUsuario { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public int PedidosRegistrados { get; set; }

    public int PedidosPreparados { get; set; }

    public int VentasRealizadas { get; set; }

    public decimal TotalVentas { get; set; }
}

// Insumos con existencias bajas
public class InsumoStockBajoDto
{
    public int IdInsumo { get; set; }

    public string NombreInsumo { get; set; } = string.Empty;

    public string UnidadMedida { get; set; } = string.Empty;

    public decimal Existencia { get; set; }

    public decimal StockMinimo { get; set; }

    public decimal CantidadFaltante { get; set; }
}
