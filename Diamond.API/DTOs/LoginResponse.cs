
namespace Diamond.API.DTOs;

public class LoginResponse
{
    public int IdUsuario { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();

    public string Token { get; set; } = string.Empty;

    public DateTime FechaExpiracion { get; set; }
}
