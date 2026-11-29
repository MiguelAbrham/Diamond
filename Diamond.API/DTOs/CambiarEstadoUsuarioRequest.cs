using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class CambiarEstadoUsuarioRequest
{
    [Required(ErrorMessage = "Debe indicar el estado del usuario.")]
    public bool? Activo { get; set; }
}