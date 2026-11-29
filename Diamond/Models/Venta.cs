namespace Diamond.Models;

public class Venta
{
    public int IdVenta { get; set; }

    public int IdPedido { get; set; }

    public DateTime FechaVenta { get; set; }

    public string MetodoPago { get; set; } = string.Empty;

    public decimal Total { get; set; }

    public decimal MontoRecibido { get; set; }

    public decimal Cambio { get; set; }

    // ==========================================
    // AUDITORÍA DE EMPLEADOS
    // ==========================================

    // Empleado que registró la venta
    public int? IdUsuarioVenta { get; set; }

    public string? NombreUsuarioVenta { get; set; }

    // Nombre para mostrar en la interfaz
    public string ResponsableVenta =>
        NombreUsuarioVenta ??
        "Sin registro de empleado";
}