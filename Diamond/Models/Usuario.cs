namespace Diamond.Models;

public class Usuario
{
    public int IdUsuario { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public List<int> IdRoles { get; set; } = new();

    public List<string> Roles { get; set; } = new();

    public string RolesTexto =>
        string.Join(", ", Roles);

    public string EstadoTexto =>
        Activo ? "Activo" : "Inactivo";

    public string AccionEstadoTexto =>
        Activo ? "Desactivar" : "Activar";

    public Color EstadoColor =>
        Activo
            ? Color.FromArgb("#2E7D32")
            : Color.FromArgb("#B71C1C");
}