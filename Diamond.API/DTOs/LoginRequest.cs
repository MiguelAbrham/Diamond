
using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class LoginRequest
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [MaxLength(50)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MaxLength(128)]
    public string Contrasena { get; set; } = string.Empty;
}
