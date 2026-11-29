namespace Diamond.Models;

public class RegistrarUsuarioRequest
{
    public string NombreCompleto { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public string Contrasena { get; set; } = string.Empty;

    public List<int> IdRoles { get; set; } = new();
}