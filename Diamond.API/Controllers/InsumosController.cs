
using Diamond.API.Data;
using Diamond.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "SoloAdministrador")]
public class InsumosController : ControllerBase
{
    private readonly DiamondDbContext _context;

    public InsumosController(DiamondDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // CONSULTAR TODOS LOS INSUMOS ACTIVOS
    // ==========================================

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Insumo>>>
        ObtenerInsumos()
    {
        var insumos = await _context.Insumos
            .AsNoTracking()
            .Where(i => i.Activo)
            .OrderBy(i => i.Nombre)
            .ToListAsync();

        return Ok(insumos);
    }

    // ==========================================
    // CONSULTAR INSUMO POR ID
    // ==========================================

    [HttpGet("{id}")]
    public async Task<ActionResult<Insumo>>
        ObtenerInsumo(int id)
    {
        var insumo = await _context.Insumos
            .AsNoTracking()
            .FirstOrDefaultAsync(i =>
                i.IdInsumo == id && i.Activo);

        if (insumo == null)
        {
            return NotFound(new
            {
                mensaje = "Insumo no encontrado."
            });
        }

        return Ok(insumo);
    }

    // ==========================================
    // REGISTRAR INSUMO
    // ==========================================

    [HttpPost]
    public async Task<ActionResult<Insumo>>
        RegistrarInsumo(Insumo insumo)
    {
        if (string.IsNullOrWhiteSpace(insumo.Nombre))
        {
            return BadRequest(new
            {
                mensaje = "El nombre es obligatorio."
            });
        }

        if (string.IsNullOrWhiteSpace(insumo.UnidadMedida))
        {
            return BadRequest(new
            {
                mensaje = "La unidad de medida es obligatoria."
            });
        }

        if (insumo.Existencia < 0 ||
            insumo.Existencia > 999999999.999m)
        {
            return BadRequest(new
            {
                mensaje = "La existencia no es válida."
            });
        }

        if (insumo.StockMinimo < 0 ||
            insumo.StockMinimo > 999999999.999m)
        {
            return BadRequest(new
            {
                mensaje = "El stock mínimo no es válido."
            });
        }

        insumo.Nombre = insumo.Nombre.Trim();

        insumo.Descripcion =
            insumo.Descripcion?.Trim() ?? string.Empty;

        insumo.UnidadMedida =
            insumo.UnidadMedida.Trim();

        // Verificar que no exista un insumo activo
        // con el mismo nombre
        var existe = await _context.Insumos
            .AnyAsync(i =>
                i.Nombre == insumo.Nombre &&
                i.Activo);

        if (existe)
        {
            return Conflict(new
            {
                mensaje = "Ya existe un insumo con ese nombre."
            });
        }

        insumo.IdInsumo = 0;
        insumo.Activo = true;

        _context.Insumos.Add(insumo);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(ObtenerInsumo),
            new { id = insumo.IdInsumo },
            insumo);
    }

    // ==========================================
    // MODIFICAR INSUMO
    // ==========================================

    [HttpPut("{id}")]
    public async Task<IActionResult>
        ModificarInsumo(int id, Insumo insumo)
    {
        var insumoActual = await _context.Insumos
            .FirstOrDefaultAsync(i =>
                i.IdInsumo == id && i.Activo);

        if (insumoActual == null)
        {
            return NotFound(new
            {
                mensaje = "Insumo no encontrado."
            });
        }

        if (string.IsNullOrWhiteSpace(insumo.Nombre))
        {
            return BadRequest(new
            {
                mensaje = "El nombre es obligatorio."
            });
        }

        if (string.IsNullOrWhiteSpace(insumo.UnidadMedida))
        {
            return BadRequest(new
            {
                mensaje = "La unidad de medida es obligatoria."
            });
        }

        if (insumo.Existencia < 0 ||
            insumo.Existencia > 999999999.999m)
        {
            return BadRequest(new
            {
                mensaje = "La existencia no es válida."
            });
        }

        if (insumo.StockMinimo < 0 ||
            insumo.StockMinimo > 999999999.999m)
        {
            return BadRequest(new
            {
                mensaje = "El stock mínimo no es válido."
            });
        }

        var nombre = insumo.Nombre.Trim();

        var unidadMedida =
            insumo.UnidadMedida.Trim();

        // Evitar cambios en la unidad de medida
        // para no afectar las cantidades de las recetas
        if (!string.Equals(
            insumoActual.UnidadMedida,
            unidadMedida,
            StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                mensaje = "No se puede modificar la unidad de medida del insumo."
            });
        }

        // Verificar nombres duplicados
        var existe = await _context.Insumos
            .AnyAsync(i =>
                i.Nombre == nombre &&
                i.IdInsumo != id &&
                i.Activo);

        if (existe)
        {
            return Conflict(new
            {
                mensaje = "Ya existe otro insumo con ese nombre."
            });
        }

        insumoActual.Nombre = nombre;

        insumoActual.Descripcion =
            insumo.Descripcion?.Trim() ?? string.Empty;

        insumoActual.Existencia =
            insumo.Existencia;

        insumoActual.StockMinimo =
            insumo.StockMinimo;

        await _context.SaveChangesAsync();

        return NoContent();
    }


    // ==========================================
    // REGISTRAR ENTRADA DE INVENTARIO
    // ==========================================

    [HttpPatch("{id}/entrada")]
    public async Task<IActionResult>
        RegistrarEntrada(int id, [FromBody] decimal cantidad)
    {
        const decimal existenciaMaxima = 999999999.999m;

        // Validar la cantidad ingresada
        if (cantidad <= 0 ||
            cantidad > existenciaMaxima ||
            decimal.Round(cantidad, 3) != cantidad)
        {
            return BadRequest(new
            {
                mensaje = "La cantidad debe ser positiva y tener un máximo de tres decimales."
            });
        }

        // Aumentar la existencia de manera atómica
        var filasActualizadas = await _context.Insumos
            .Where(i =>
                i.IdInsumo == id &&
                i.Activo &&
                i.Existencia <= existenciaMaxima - cantidad)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    i => i.Existencia,
                    i => i.Existencia + cantidad));

        if (filasActualizadas == 0)
        {
            var existe = await _context.Insumos
                .AnyAsync(i =>
                    i.IdInsumo == id &&
                    i.Activo);

            if (!existe)
            {
                return NotFound(new
                {
                    mensaje = "Insumo no encontrado."
                });
            }

            return BadRequest(new
            {
                mensaje = "La entrada supera la existencia máxima permitida."
            });
        }

        return NoContent();
    }


    // ==========================================
    // DESACTIVAR INSUMO
    // ==========================================

    [HttpDelete("{id}")]
    public async Task<IActionResult>
        DesactivarInsumo(int id)
    {
        var insumo = await _context.Insumos
            .FirstOrDefaultAsync(i =>
                i.IdInsumo == id && i.Activo);

        if (insumo == null)
        {
            return NotFound(new
            {
                mensaje = "Insumo no encontrado."
            });
        }

        // Verificar si el insumo está asociado
        // a alguna receta de un producto activo
        var tieneRecetas = await _context.RecetaDetalles
            .AnyAsync(r =>
                r.IdInsumo == id &&
                r.Producto.Activo);

        if (tieneRecetas)
        {
            return Conflict(new
            {
                mensaje = "No se puede desactivar el insumo porque está asociado a recetas de productos activos."
            });
        }

        // Desactivación lógica
        insumo.Activo = false;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
