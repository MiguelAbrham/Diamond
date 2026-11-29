
using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class RegistrarRecetaRequest
{
    [Range(1, int.MaxValue)]
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue)]
    public int IdInsumo { get; set; }

    public decimal CantidadNecesaria { get; set; }
}
