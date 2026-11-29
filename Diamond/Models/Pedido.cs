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

    // ==========================================
    // AUDITORÍA DE EMPLEADOS
    // ==========================================

    // Empleado que registró el pedido
    public int? IdUsuarioRegistro { get; set; }

    public string? NombreUsuarioRegistro { get; set; }

    // Empleado que finalizó la preparación
    public int? IdUsuarioPreparacion { get; set; }

    public string? NombreUsuarioPreparacion { get; set; }

    // Nombres para mostrar en la interfaz
    public string ResponsableRegistro =>
        NombreUsuarioRegistro ??
        "Sin registro de empleado";

    public string ResponsablePreparacion =>
        NombreUsuarioPreparacion ??
        (IdUsuarioPreparacion.HasValue ||
         InventarioDescontado
            ? "Sin nombre disponible"
            : "Pendiente de preparación");
}