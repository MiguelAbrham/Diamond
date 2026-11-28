
using System.ComponentModel.DataAnnotations;

namespace Diamond.API.Models
{
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
            = new List<UsuarioRol>();
    }
}
