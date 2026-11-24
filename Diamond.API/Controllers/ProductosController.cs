using Diamond.API.Data;
using Diamond.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductosController : ControllerBase
{
    private readonly DiamondDbContext _context;

    public ProductosController(DiamondDbContext context)
    {
        _context = context;
    }

    // Obtener todos los productos activos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Producto>>> ObtenerProductos()
    {
        var productos = await _context.Productos
            .Where(p => p.Activo)
            .ToListAsync();

        return Ok(productos);
    }
    // Registrar un nuevo producto
    [HttpPost]
    public async Task<ActionResult<Producto>> RegistrarProducto(Producto producto)
    {
        if (producto.Precio <= 0)
        {
            return BadRequest("El precio debe ser mayor a cero.");
        }

        producto.IdProducto = 0;
        producto.Activo = true;

        _context.Productos.Add(producto);

        await _context.SaveChangesAsync();

        return StatusCode(201, producto);
    }
}