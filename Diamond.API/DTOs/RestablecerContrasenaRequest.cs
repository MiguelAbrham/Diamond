using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class RestablecerContrasenaRequest
{
    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [StringLength(128, MinimumLength = 12,
        ErrorMessage = "La contraseña debe tener entre 12 y 128 caracteres.")]
    public string NuevaContrasena { get; set; } = string.Empty;
}