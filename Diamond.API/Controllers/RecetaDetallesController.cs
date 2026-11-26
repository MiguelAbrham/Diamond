using Diamond.API.Data;
using Diamond.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RecetaDetallesController : ControllerBase
{
    private readonly DiamondDbContext _context;

    public RecetaDetallesController(DiamondDbContext context)
    {
        _context = context;
    }

    // Consultar la receta de un producto
    [HttpGet("producto/{id}")]
    public async Task<ActionResult<IEnumerable<RecetaDetalle>>>
        ObtenerRecetaPorProducto(int id)
    {
        bool existeProducto = await _context.Productos
            .AnyAsync(p => p.IdProducto == id && p.Activo);

        if (!existeProducto)
        {
            return NotFound(
                "El producto no existe o está desactivado.");
        }

        var receta = await _context.RecetaDetalles
            .AsNoTracking()
            .Include(r => r.Insumo)
            .Where(r => r.IdProducto == id)
            .OrderBy(r => r.Insumo.Nombre)
            .ToListAsync();

        return Ok(receta);
    }

    // Consultar un detalle de receta por su ID
    [HttpGet("{id}")]
    public async Task<ActionResult<RecetaDetalle>>
        ObtenerRecetaDetalle(int id)
    {
        var detalle = await _context.RecetaDetalles
            .AsNoTracking()
            .Include(r => r.Insumo)
            .FirstOrDefaultAsync(r => r.IdRecetaDetalle == id);

        if (detalle == null)
        {
            return NotFound(
                "El detalle de la receta no existe.");
        }

        return Ok(detalle);
    }
    // Registrar un insumo en la receta de un producto
    [HttpPost]
    public async Task<ActionResult<RecetaDetalle>>
        RegistrarRecetaDetalle(RegistrarRecetaRequest solicitud)
    {
        if (solicitud.CantidadNecesaria <= 0 ||
            solicitud.CantidadNecesaria > 999999999.999m ||
            decimal.Round(solicitud.CantidadNecesaria, 3)
                != solicitud.CantidadNecesaria)
        {
            return BadRequest(
                "La cantidad debe ser positiva y tener máximo tres decimales.");
        }

        // Verificar que el producto exista y esté activo
        bool existeProducto = await _context.Productos
            .AnyAsync(p =>
                p.IdProducto == solicitud.IdProducto &&
                p.Activo);

        if (!existeProducto)
        {
            return NotFound(
                "El producto no existe o está desactivado.");
        }

        // Verificar que el insumo exista y esté activo
        var insumo = await _context.Insumos
            .FirstOrDefaultAsync(i =>
                i.IdInsumo == solicitud.IdInsumo &&
                i.Activo);

        if (insumo == null)
        {
            return NotFound(
                "El insumo no existe o está desactivado.");
        }

        // Evitar insumos duplicados en la misma receta
        bool existeDetalle = await _context.RecetaDetalles
            .AnyAsync(r =>
                r.IdProducto == solicitud.IdProducto &&
                r.IdInsumo == solicitud.IdInsumo);

        if (existeDetalle)
        {
            return BadRequest(
                "Este insumo ya pertenece a la receta.");
        }

        var detalle = new RecetaDetalle
        {
            IdProducto = solicitud.IdProducto,
            IdInsumo = solicitud.IdInsumo,
            CantidadNecesaria = solicitud.CantidadNecesaria
        };

        _context.RecetaDetalles.Add(detalle);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when
            (ex.InnerException is MySqlConnector.MySqlException
            { Number: 1062 })
        {
            return Conflict(
                "Este insumo ya pertenece a la receta.");
        }

        return CreatedAtAction(
            nameof(ObtenerRecetaDetalle),
            new { id = detalle.IdRecetaDetalle },
            detalle);
    }

    // Modificar la cantidad de un insumo en una receta
    [HttpPut("{id}")]
    public async Task<IActionResult> ModificarRecetaDetalle(
        int id, ModificarRecetaRequest solicitud)
    {
        var detalle = await _context.RecetaDetalles
            .Include(r => r.Producto)
            .Include(r => r.Insumo)
            .FirstOrDefaultAsync(r =>
                r.IdRecetaDetalle == id);

        if (detalle == null)
        {
            return NotFound(
                "El detalle de la receta no existe.");
        }

        if (!detalle.Producto.Activo)
        {
            return BadRequest(
                "El producto está desactivado.");
        }

        if (!detalle.Insumo.Activo)
        {
            return BadRequest(
                "El insumo está desactivado.");
        }

        if (solicitud.CantidadNecesaria <= 0 ||
            solicitud.CantidadNecesaria > 999999999.999m ||
            decimal.Round(solicitud.CantidadNecesaria, 3)
                != solicitud.CantidadNecesaria)
        {
            return BadRequest(
                "La cantidad debe ser positiva y tener máximo tres decimales.");
        }

        detalle.CantidadNecesaria =
            solicitud.CantidadNecesaria;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Eliminar un insumo de la receta de un producto
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarRecetaDetalle(int id)
    {
        var detalle = await _context.RecetaDetalles
            .FindAsync(id);

        if (detalle == null)
        {
            return NotFound(
                "El detalle de la receta no existe.");
        }

        _context.RecetaDetalles.Remove(detalle);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Datos necesarios para modificar una receta
    public class ModificarRecetaRequest
    {
        public decimal CantidadNecesaria { get; set; }
    }

    // Datos necesarios para registrar una receta
    public class RegistrarRecetaRequest
    {
        public int IdProducto { get; set; }

        public int IdInsumo { get; set; }

        public decimal CantidadNecesaria { get; set; }
    }
}