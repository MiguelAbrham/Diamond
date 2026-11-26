using Diamond.API.Data;
using Diamond.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InsumosController : ControllerBase
{
    private readonly DiamondDbContext _context;

    public InsumosController(DiamondDbContext context)
    {
        _context = context;
    }

    // Consultar todos los insumos activos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Insumo>>> ObtenerInsumos()
    {
        return await _context.Insumos
            .Where(i => i.Activo)
            .OrderBy(i => i.Nombre)
            .ToListAsync();
    }

    // Consultar un insumo por su ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Insumo>> ObtenerInsumo(int id)
    {
        var insumo = await _context.Insumos.FindAsync(id);

        if (insumo == null || !insumo.Activo)
        {
            return NotFound("El insumo no existe o está desactivado.");
        }

        return Ok(insumo);
    }

    // Registrar un nuevo insumo
    [HttpPost]
    public async Task<ActionResult<Insumo>> RegistrarInsumo(Insumo insumo)
    {
        if (string.IsNullOrWhiteSpace(insumo.Nombre))
        {
            return BadRequest("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(insumo.UnidadMedida))
        {
            return BadRequest("La unidad de medida es obligatoria.");
        }

        if (insumo.Existencia < 0 || insumo.StockMinimo < 0)
        {
            return BadRequest("Las cantidades no pueden ser negativas.");
        }

        insumo.Nombre = insumo.Nombre.Trim();
        insumo.UnidadMedida = insumo.UnidadMedida.Trim();

        bool existe = await _context.Insumos
            .AnyAsync(i => i.Nombre == insumo.Nombre);

        if (existe)
        {
            return BadRequest("Ya existe un insumo con ese nombre.");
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

    // Modificar un insumo existente
    [HttpPut("{id}")]
    public async Task<IActionResult> ModificarInsumo(
        int id, Insumo insumo)
    {
        var insumoExistente = await _context.Insumos.FindAsync(id);

        if (insumoExistente == null || !insumoExistente.Activo)
        {
            return NotFound("El insumo no existe o está desactivado.");
        }

        if (string.IsNullOrWhiteSpace(insumo.Nombre))
        {
            return BadRequest("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(insumo.UnidadMedida))
        {
            return BadRequest("La unidad de medida es obligatoria.");
        }

        if (insumo.StockMinimo < 0)
        {
            return BadRequest("El stock mínimo no puede ser negativo.");
        }

        string nombre = insumo.Nombre.Trim();

        bool existe = await _context.Insumos.AnyAsync(i =>
            i.Nombre == nombre && i.IdInsumo != id);

        if (existe)
        {
            return BadRequest("Ya existe otro insumo con ese nombre.");
        }

        // Evitar cambios de unidad que afecten el inventario
        if (insumoExistente.UnidadMedida != insumo.UnidadMedida.Trim())
        {
            return BadRequest("No se permite cambiar la unidad de medida.");
        }

        insumoExistente.Nombre = nombre;
        insumoExistente.Descripcion = insumo.Descripcion;
        insumoExistente.StockMinimo = insumo.StockMinimo;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Desactivar un insumo
    [HttpDelete("{id}")]
    public async Task<IActionResult> DesactivarInsumo(int id)
    {
        var insumo = await _context.Insumos.FindAsync(id);

        if (insumo == null || !insumo.Activo)
        {
            return NotFound("El insumo no existe o está desactivado.");
        }

        bool tieneRecetas = await _context.RecetaDetalles
            .AnyAsync(r => r.IdInsumo == id && r.Producto.Activo);

        if (tieneRecetas)
        {
            return BadRequest(
                "No se puede desactivar porque pertenece a una receta de un producto activo.");
        }

        insumo.Activo = false;

        await _context.SaveChangesAsync();

        return NoContent();
    }
    // Registrar entrada de insumos
    [HttpPatch("{id}/entrada")]
    public async Task<IActionResult> RegistrarEntrada(
        int id, [FromBody] decimal cantidad)
    {
        if (cantidad <= 0)
        {
            return BadRequest(
                "La cantidad debe ser mayor que cero.");
        }

        int filasAfectadas = await _context.Insumos
            .Where(i => i.IdInsumo == id && i.Activo)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    i => i.Existencia,
                    i => i.Existencia + cantidad));

        if (filasAfectadas == 0)
        {
            return NotFound(
                "El insumo no existe o está desactivado.");
        }

        return NoContent();
    }
}