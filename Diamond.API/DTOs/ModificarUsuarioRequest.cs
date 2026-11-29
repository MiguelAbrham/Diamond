using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class ModificarUsuarioRequest
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [MaxLength(100)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(50, MinimumLength = 3)]
    public string NombreUsuario { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(150)]
    public string? Correo { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Debe seleccionar al menos un rol.")]
    public List<int> IdRoles { get; set; } = new();
}