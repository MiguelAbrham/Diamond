using System.ComponentModel.DataAnnotations;

namespace Diamond.API.DTOs;

public class RegistrarPedidoDetalleDto
{
    [Range(1, int.MaxValue)]
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }
}