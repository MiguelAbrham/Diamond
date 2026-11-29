
using Diamond.API.Data;
using Diamond.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductosController : ControllerBase
{
    private readonly DiamondDbContext _context;

    public ProductosController(DiamondDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // CONSULTAR TODOS LOS PRODUCTOS ACTIVOS
    // ==========================================

    [HttpGet]
    [Authorize(Policy = "ConsultarProductos")]
    public async Task<ActionResult<IEnumerable<Producto>>>
        ObtenerProductos()
    {
        var productos = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();

        return Ok(productos);
    }

    // ==========================================
    // CONSULTAR PRODUCTO POR ID
    // ==========================================

    [HttpGet("{id}")]
    [Authorize(Policy = "ConsultarProductos")]
    public async Task<ActionResult<Producto>>
        ObtenerProducto(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.IdProducto == id && p.Activo);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        return Ok(producto);
    }

    // ==========================================
    // REGISTRAR PRODUCTO
    // ==========================================

    [HttpPost]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<ActionResult<Producto>>
        RegistrarProducto(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
        {
            return BadRequest(new
            {
                mensaje = "El nombre es obligatorio."
            });
        }

        if (string.IsNullOrWhiteSpace(producto.Categoria))
        {
            return BadRequest(new
            {
                mensaje = "La categoría es obligatoria."
            });
        }

        if (producto.Precio <= 0 ||
            producto.Precio > 99999999.99m)
        {
            return BadRequest(new
            {
                mensaje = "El precio no es válido."
            });
        }

        producto.Nombre =
            producto.Nombre.Trim();

        producto.Categoria =
            producto.Categoria.Trim();

        producto.Descripcion =
            producto.Descripcion?.Trim() ?? string.Empty;

        producto.ImagenUrl =
            producto.ImagenUrl?.Trim();

        producto.ModoPreparacion =
            producto.ModoPreparacion?.Trim();

        // Verificar que no exista un producto activo
        // con el mismo nombre
        var existe = await _context.Productos
            .AnyAsync(p =>
                p.Nombre == producto.Nombre &&
                p.Activo);

        if (existe)
        {
            return Conflict(new
            {
                mensaje = "Ya existe un producto con ese nombre."
            });
        }

        producto.IdProducto = 0;
        producto.Activo = true;

        _context.Productos.Add(producto);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(ObtenerProducto),
            new { id = producto.IdProducto },
            producto);
    }

    // ==========================================
    // MODIFICAR PRODUCTO
    // ==========================================

    [HttpPut("{id}")]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<IActionResult>
        ModificarProducto(int id, Producto producto)
    {
        var productoActual = await _context.Productos
            .FirstOrDefaultAsync(p =>
                p.IdProducto == id && p.Activo);

        if (productoActual == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        if (string.IsNullOrWhiteSpace(producto.Nombre))
        {
            return BadRequest(new
            {
                mensaje = "El nombre es obligatorio."
            });
        }

        if (string.IsNullOrWhiteSpace(producto.Categoria))
        {
            return BadRequest(new
            {
                mensaje = "La categoría es obligatoria."
            });
        }

        if (producto.Precio <= 0 ||
            producto.Precio > 99999999.99m)
        {
            return BadRequest(new
            {
                mensaje = "El precio no es válido."
            });
        }

        var nombre = producto.Nombre.Trim();

        // Verificar que otro producto no tenga
        // el mismo nombre
        var existe = await _context.Productos
            .AnyAsync(p =>
                p.Nombre == nombre &&
                p.IdProducto != id &&
                p.Activo);

        if (existe)
        {
            return Conflict(new
            {
                mensaje = "Ya existe otro producto con ese nombre."
            });
        }

        productoActual.Nombre = nombre;

        productoActual.Descripcion =
            producto.Descripcion?.Trim() ?? string.Empty;

        productoActual.Categoria =
            producto.Categoria.Trim();

        productoActual.Precio =
            producto.Precio;

        productoActual.ImagenUrl =
            producto.ImagenUrl?.Trim();

        productoActual.ModoPreparacion =
            producto.ModoPreparacion?.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ==========================================
    // DESACTIVAR PRODUCTO
    // ==========================================

    [HttpDelete("{id}")]
    [Authorize(Policy = "SoloAdministrador")]
    public async Task<IActionResult>
        DesactivarProducto(int id)
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(p =>
                p.IdProducto == id && p.Activo);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "Producto no encontrado."
            });
        }

        // Desactivación lógica para conservar
        // el historial de pedidos y ventas
        producto.Activo = false;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
