
namespace Diamond.API.DTOs;

public class UsuarioResponse
{
    public int IdUsuario { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public List<int> IdRoles { get; set; } = new();

    public List<string> Roles { get; set; } = new();
}
