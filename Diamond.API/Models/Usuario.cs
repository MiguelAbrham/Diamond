using System.ComponentModel.DataAnnotations;

namespace Diamond.API.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [MaxLength(150)]
        [EmailAddress]
        public string? Correo { get; set; }

        [Required]
        [MaxLength(500)]
        public string ContrasenaHash { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        [ConcurrencyCheck]
        public int VersionSeguridad { get; set; } = 1;

        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
            = new List<UsuarioRol>();
    }
}