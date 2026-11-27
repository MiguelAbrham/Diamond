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
        producto.ModoPreparacion = producto.ModoPreparacion?.Trim();

        _context.Productos.Add(producto);

        await _context.SaveChangesAsync();

        return StatusCode(201, producto);
    }
    // Consultar un producto por su ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Producto>> ObtenerProductoPorId(int id)
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.IdProducto == id && p.Activo);

        if (producto == null)
        {
            return NotFound("El producto no existe o está desactivado.");
        }

        return Ok(producto);
    }
    // Modificar un producto
    [HttpPut("{id}")]
    public async Task<ActionResult<Producto>> ModificarProducto(
        int id, Producto producto)
    {
        var productoExistente = await _context.Productos
            .FirstOrDefaultAsync(p => p.IdProducto == id && p.Activo);

        if (productoExistente == null)
        {
            return NotFound("El producto no existe o está desactivado.");
        }

        if (string.IsNullOrWhiteSpace(producto.Nombre))
        {
            return BadRequest("El nombre del producto es obligatorio.");
        }

        if (producto.Precio <= 0)
        {
            return BadRequest("El precio debe ser mayor a cero.");
        }

        productoExistente.Nombre = producto.Nombre;
        productoExistente.Descripcion = producto.Descripcion;
        productoExistente.Categoria = producto.Categoria;
        productoExistente.Precio = producto.Precio;
        productoExistente.ImagenUrl = producto.ImagenUrl;
        productoExistente.ModoPreparacion = producto.ModoPreparacion?.Trim();

        await _context.SaveChangesAsync();

        return Ok(productoExistente);
    }
    // Desactivar un producto
    [HttpDelete("{id}")]
    public async Task<IActionResult> DesactivarProducto(int id)
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.IdProducto == id && p.Activo);

        if (producto == null)
        {
            return NotFound("El producto no existe o está desactivado.");
        }

        producto.Activo = false;

        await _context.SaveChangesAsync();

        return Ok("Producto desactivado correctamente.");
    }
}