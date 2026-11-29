namespace Diamond.Models;

public class ModificarUsuarioRequest
{
    public string NombreCompleto { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public List<int> IdRoles { get; set; } = new();
}