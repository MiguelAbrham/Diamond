
using Diamond.API.Data;
using Diamond.API.Models;
using Diamond.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System.Data;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "GestionVentas")]
public class VentasController : ControllerBase
{
    private readonly DiamondDbContext _context;

    public VentasController(DiamondDbContext context)
    {
        _context = context;
    }

    // Consultar todas las ventas
    [HttpGet]
    public async Task<ActionResult<List<Venta>>> ObtenerVentas()
    {
        var ventas = await _context.Ventas
            .AsNoTracking()
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync();

        return Ok(ventas);
    }

    // Consultar una venta por su ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Venta>> ObtenerVenta(int id)
    {
        var venta = await _context.Ventas
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.IdVenta == id);

        if (venta == null)
        {
            return NotFound("La venta no existe.");
        }

        return Ok(venta);
    }

    // Consultar pedidos pendientes de cobro
    [HttpGet("pendientes")]
    public async Task<ActionResult<List<Pedido>>>
        ObtenerPedidosPendientes()
    {
        var pedidos = await _context.Pedidos
            .AsNoTracking()
            .Where(p =>
                p.Estado == "Realizado" &&
                p.InventarioDescontado &&
                !_context.Ventas.Any(v =>
                    v.IdPedido == p.IdPedido))
            .OrderBy(p => p.FechaRealizado)
            .ToListAsync();

        return Ok(pedidos);
    }

    // Consultar la venta asociada a un pedido
    [HttpGet("pedido/{idPedido:int}")]
    public async Task<ActionResult<Venta>>
        ObtenerVentaPorPedido(int idPedido)
    {
        var venta = await _context.Ventas
            .AsNoTracking()
            .FirstOrDefaultAsync(v =>
                v.IdPedido == idPedido);

        if (venta == null)
        {
            return NotFound(
                "El pedido no tiene una venta registrada.");
        }

        return Ok(venta);
    }

    // Registrar una nueva venta
    [HttpPost]
    public async Task<ActionResult<Venta>> RegistrarVenta(
        RegistrarVentaDto solicitud)
    {
        // Validar y normalizar el método de pago
        string? metodoPago = solicitud.MetodoPago?
            .Trim()
            .ToLowerInvariant() switch
        {
            "efectivo" => "Efectivo",
            "tarjeta" => "Tarjeta",
            "transferencia" => "Transferencia",
            _ => null
        };

        if (metodoPago == null)
        {
            return BadRequest(
                "El método de pago no es válido. " +
                "Seleccione efectivo, tarjeta o transferencia.");
        }

        try
        {
            // Iniciar una transacción
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // Buscar el pedido
            var pedido = await _context.Pedidos
                .FirstOrDefaultAsync(p =>
                    p.IdPedido == solicitud.IdPedido);

            if (pedido == null)
            {
                return NotFound("El pedido no existe.");
            }

            // Verificar que no exista una venta registrada
            var existeVenta = await _context.Ventas
                .AnyAsync(v =>
                    v.IdPedido == solicitud.IdPedido);

            if (existeVenta ||
                pedido.Estado == "Venta realizada")
            {
                return Conflict(
                    "Este pedido ya tiene una venta registrada.");
            }

            // Verificar que el pedido haya terminado en cocina
            if (pedido.Estado != "Realizado")
            {
                return BadRequest(
                    "Solo se pueden cobrar los pedidos realizados.");
            }

            // Verificar que el inventario ya fue descontado
            if (!pedido.InventarioDescontado)
            {
                return BadRequest(
                    "El inventario del pedido aún no ha sido descontado.");
            }

            // Obtener el total directamente de la base de datos
            decimal total = pedido.Total;

            if (total <= 0 || total > 99999999.99m)
            {
                return BadRequest(
                    "El total del pedido no es válido.");
            }

            decimal montoRecibido;
            decimal cambio = 0;

            // Validar el pago en efectivo
            if (metodoPago == "Efectivo")
            {
                if (!solicitud.MontoRecibido.HasValue)
                {
                    return BadRequest(
                        "Debe ingresar el monto recibido.");
                }

                montoRecibido =
                    solicitud.MontoRecibido.Value;

                // Validar el límite monetario
                if (montoRecibido < 0 ||
                    montoRecibido > 99999999.99m)
                {
                    return BadRequest(
                        "El monto recibido no es válido.");
                }

                // Validar un máximo de dos decimales
                if (decimal.Round(montoRecibido, 2) !=
                    montoRecibido)
                {
                    return BadRequest(
                        "El monto recibido debe tener " +
                        "como máximo dos decimales.");
                }

                // Verificar que el dinero sea suficiente
                if (montoRecibido < total)
                {
                    return BadRequest(
                        "El monto recibido es insuficiente.");
                }

                // Calcular el cambio
                cambio = montoRecibido - total;
            }
            else
            {
                // Tarjeta y transferencia
                if (solicitud.MontoRecibido.HasValue &&
                    solicitud.MontoRecibido.Value != total)
                {
                    return BadRequest(
                        "El importe del pago debe coincidir " +
                        "con el total del pedido.");
                }

                montoRecibido = total;
                cambio = 0;
            }

            // Crear la venta
            var venta = new Venta
            {
                IdPedido = pedido.IdPedido,
                FechaVenta = DateTime.UtcNow,
                MetodoPago = metodoPago,
                Total = total,
                MontoRecibido = montoRecibido,
                Cambio = cambio
            };

            // Agregar la venta
            _context.Ventas.Add(venta);

            // Actualizar el estado del pedido
            pedido.Estado = "Venta realizada";

            // Guardar ambos cambios
            await _context.SaveChangesAsync();

            // Confirmar la transacción
            await transaccion.CommitAsync();

            return CreatedAtAction(
                nameof(ObtenerVenta),
                new { id = venta.IdVenta },
                venta);
        }
        catch (MySqlException ex)
            when (ex.Number == 1062)
        {
            return Conflict(
                "Este pedido ya tiene una venta registrada.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  mysqlEx.Number == 1062)
        {
            return Conflict(
                "Este pedido ya tiene una venta registrada.");
        }
        catch (MySqlException ex)
            when (ex.Number == 1213 || ex.Number == 1205)
        {
            return Conflict(
                "Otro proceso está actualizando los datos. " +
                "Consulte si la venta fue registrada antes de reintentar.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  (mysqlEx.Number == 1213 ||
                   mysqlEx.Number == 1205))
        {
            return Conflict(
                "Otro proceso está actualizando los datos. " +
                "Consulte si la venta fue registrada antes de reintentar.");
        }
        catch (InvalidOperationException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  (mysqlEx.Number == 1213 ||
                   mysqlEx.Number == 1205))
        {
            return Conflict(
                "Otro proceso está actualizando los datos. " +
                "Consulte si la venta fue registrada antes de reintentar.");
        }
    }
}
