
using Diamond.API.Data;
using Diamond.API.DTOs;
using Diamond.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "SoloAdministrador")]
public class RecetaDetallesController : ControllerBase
{
    private readonly DiamondDbContext _context;

    public RecetaDetallesController(DiamondDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // CONSULTAR TODAS LAS RECETAS
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> ObtenerRecetas()
    {
        var recetas = await _context.RecetaDetalles
            .AsNoTracking()
            .Include(r => r.Producto)
            .Include(r => r.Insumo)
            .OrderBy(r => r.Producto.Nombre)
            .ThenBy(r => r.Insumo.Nombre)
            .ToListAsync();

        return Ok(recetas);
    }

    // ==========================================
    // CONSULTAR RECETA POR PRODUCTO
    // ==========================================

    [HttpGet("producto/{id}")]
    public async Task<IActionResult>
        ObtenerRecetaPorProducto(int id)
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

        var receta = await _context.RecetaDetalles
            .AsNoTracking()
            .Include(r => r.Producto)
            .Include(r => r.Insumo)
            .Where(r => r.IdProducto == id)
            .OrderBy(r => r.Insumo.Nombre)
            .ToListAsync();

        return Ok(receta);
    }

    // ==========================================
    // CONSULTAR DETALLE DE RECETA POR ID
    // ==========================================

    [HttpGet("{id}")]
    public async Task<IActionResult>
        ObtenerRecetaDetalle(int id)
    {
        var receta = await _context.RecetaDetalles
            .AsNoTracking()
            .Include(r => r.Producto)
            .Include(r => r.Insumo)
            .FirstOrDefaultAsync(r =>
                r.IdRecetaDetalle == id);

        if (receta == null)
        {
            return NotFound(new
            {
                mensaje = "Detalle de receta no encontrado."
            });
        }

        return Ok(receta);
    }

    // ==========================================
    // REGISTRAR INGREDIENTE EN UNA RECETA
    // ==========================================

    [HttpPost]
    public async Task<IActionResult>
        RegistrarReceta(RegistrarRecetaRequest request)
    {
        // Validar la cantidad necesaria
        if (request.CantidadNecesaria <= 0 ||
            request.CantidadNecesaria > 999999999.999m ||
            decimal.Round(request.CantidadNecesaria, 3)
                != request.CantidadNecesaria)
        {
            return BadRequest(new
            {
                mensaje = "La cantidad debe ser mayor a cero y tener un máximo de tres decimales."
            });
        }

        // Verificar que el producto exista y esté activo
        var producto = await _context.Productos
            .FirstOrDefaultAsync(p =>
                p.IdProducto == request.IdProducto &&
                p.Activo);

        if (producto == null)
        {
            return NotFound(new
            {
                mensaje = "El producto no existe o está desactivado."
            });
        }

        // Verificar que el insumo exista y esté activo
        var insumo = await _context.Insumos
            .FirstOrDefaultAsync(i =>
                i.IdInsumo == request.IdInsumo &&
                i.Activo);

        if (insumo == null)
        {
            return NotFound(new
            {
                mensaje = "El insumo no existe o está desactivado."
            });
        }

        // Evitar ingredientes duplicados
        var existe = await _context.RecetaDetalles
            .AnyAsync(r =>
                r.IdProducto == request.IdProducto &&
                r.IdInsumo == request.IdInsumo);

        if (existe)
        {
            return Conflict(new
            {
                mensaje = "El insumo ya está registrado en la receta de este producto."
            });
        }

        // Crear el detalle de receta
        var receta = new RecetaDetalle
        {
            IdProducto = request.IdProducto,
            IdInsumo = request.IdInsumo,
            CantidadNecesaria = request.CantidadNecesaria
        };

        _context.RecetaDetalles.Add(receta);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlConnector.MySqlException mysql
                  && mysql.Number == 1062)
        {
            return Conflict(new
            {
                mensaje = "El insumo ya está registrado en esta receta."
            });
        }

        return CreatedAtAction(
            nameof(ObtenerRecetaDetalle),
            new { id = receta.IdRecetaDetalle },
            receta);
    }

    // ==========================================
    // MODIFICAR CANTIDAD DE UN INGREDIENTE
    // ==========================================

    [HttpPut("{id}")]
    public async Task<IActionResult>
        ModificarReceta(int id, ModificarRecetaRequest request)
    {
        var receta = await _context.RecetaDetalles
            .Include(r => r.Producto)
            .Include(r => r.Insumo)
            .FirstOrDefaultAsync(r =>
                r.IdRecetaDetalle == id);

        if (receta == null)
        {
            return NotFound(new
            {
                mensaje = "Detalle de receta no encontrado."
            });
        }

        // Validar la cantidad necesaria
        if (request.CantidadNecesaria <= 0 ||
            request.CantidadNecesaria > 999999999.999m ||
            decimal.Round(request.CantidadNecesaria, 3)
                != request.CantidadNecesaria)
        {
            return BadRequest(new
            {
                mensaje = "La cantidad debe ser mayor a cero y tener un máximo de tres decimales."
            });
        }

        // Verificar que el producto esté activo
        if (!receta.Producto.Activo)
        {
            return BadRequest(new
            {
                mensaje = "El producto está desactivado."
            });
        }

        // Verificar que el insumo esté activo
        if (!receta.Insumo.Activo)
        {
            return BadRequest(new
            {
                mensaje = "El insumo está desactivado."
            });
        }

        // Actualizar únicamente la cantidad necesaria
        receta.CantidadNecesaria =
            request.CantidadNecesaria;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ==========================================
    // ELIMINAR INGREDIENTE DE UNA RECETA
    // ==========================================

    [HttpDelete("{id}")]
    public async Task<IActionResult>
        EliminarRecetaDetalle(int id)
    {
        var receta = await _context.RecetaDetalles
            .FirstOrDefaultAsync(r =>
                r.IdRecetaDetalle == id);

        if (receta == null)
        {
            return NotFound(new
            {
                mensaje = "Detalle de receta no encontrado."
            });
        }

        // Eliminar únicamente la relación
        // entre el producto y el insumo
        _context.RecetaDetalles.Remove(receta);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
