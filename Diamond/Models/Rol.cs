namespace Diamond.Models;

public class Rol
{
    public int IdRol { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool Seleccionado { get; set; }
}