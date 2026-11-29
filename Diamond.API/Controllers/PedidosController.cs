using Diamond.API.Data;
using Diamond.API.Services;
using Microsoft.AspNetCore.Authorization;
using Diamond.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Diamond.API.DTOs;
using MySqlConnector;
using System.Data;
using System.Security.Claims;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly DiamondDbContext _context;
    private readonly AuditoriaService _auditoriaService;

    public PedidosController(
        DiamondDbContext context,
        AuditoriaService auditoriaService)
    {
        _context = context;
        _auditoriaService = auditoriaService;
    }

    // Consultar todos los pedidos
    [HttpGet]
    [Authorize(Policy = "ConsultarPedidos")]
    public async Task<ActionResult<List<Pedido>>> ObtenerPedidos()
    {
        var pedidos = await _context.Pedidos
            .AsNoTracking()
            .OrderByDescending(p => p.FechaPedido)
            .ToListAsync();

        await _auditoriaService.CargarResponsablesPedidosAsync(pedidos);

        return Ok(pedidos);
    }

    // Consultar un pedido por su ID
    [HttpGet("{id:int}")]
    [Authorize(Policy = "ConsultarPedidos")]
    public async Task<ActionResult<Pedido>> ObtenerPedido(int id)
    {
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        if (pedido == null)
        {
            return NotFound("El pedido no existe.");
        }

        await _auditoriaService.CargarResponsablesPedidoAsync(pedido);

        return Ok(pedido);
    }

    // Consultar pedidos por su estado
    [HttpGet("estado/{estado}")]
    [Authorize(Policy = "ConsultarPedidos")]
    public async Task<ActionResult<List<Pedido>>> ObtenerPedidosPorEstado(
        string estado)
    {
        var pedidos = await _context.Pedidos
            .AsNoTracking()
            .Where(p => p.Estado == estado)
            .OrderBy(p => p.FechaPedido)
            .ToListAsync();

        await _auditoriaService.CargarResponsablesPedidosAsync(pedidos);

        return Ok(pedidos);
    }
    // Registrar un nuevo pedido
    [HttpPost]
    [Authorize(Policy = "GestionPedidos")]
    public async Task<ActionResult<Pedido>> RegistrarPedido(
        RegistrarPedidoDto solicitud)
    {
        // Obtener el empleado desde el token JWT validado
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int idUsuario) || idUsuario <= 0)
        {
            return Unauthorized("No se pudo identificar al empleado.");
        }

        // Validar que el pedido tenga productos
        if (solicitud.Detalles == null ||
            solicitud.Detalles.Count == 0)
        {
            return BadRequest(
                "El pedido debe contener al menos un producto.");
        }

        // Validar que no existan productos duplicados
        if (solicitud.Detalles
            .GroupBy(d => d.IdProducto)
            .Any(g => g.Count() > 1))
        {
            return BadRequest(
                "No se permiten productos duplicados en el pedido.");
        }

        // Crear el pedido
        var pedido = new Pedido
        {
            FechaPedido = DateTime.UtcNow,
            Estado = "Pendiente",
            Observaciones = solicitud.Observaciones?.Trim(),
            Total = 0,
            InventarioDescontado = false,
            IdUsuarioRegistro = idUsuario,

            NombreCliente = solicitud.NombreCliente.Trim(),

            TelefonoCliente = string.IsNullOrWhiteSpace(solicitud.TelefonoCliente)
                ? null
                : solicitud.TelefonoCliente.Trim(),

            CorreoCliente = string.IsNullOrWhiteSpace(solicitud.CorreoCliente)
                ? null
                : solicitud.CorreoCliente.Trim()
        };

        var detalles = new List<PedidoDetalle>();

        // Recorrer los productos solicitados
        foreach (var detalle in solicitud.Detalles)
        {
            // Validar la cantidad
            if (detalle.Cantidad <= 0)
            {
                return BadRequest(
                    "La cantidad debe ser mayor que cero.");
            }

            // Buscar el producto en la base de datos
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p =>
                    p.IdProducto == detalle.IdProducto &&
                    p.Activo);

            if (producto == null)
            {
                return BadRequest(
                    $"El producto {detalle.IdProducto} " +
                    "no existe o está desactivado.");
            }

            // Calcular el subtotal
            decimal subtotal =
                producto.Precio * detalle.Cantidad;

            // Validar el límite monetario de MySQL
            if (subtotal > 99999999.99m ||
                pedido.Total + subtotal > 99999999.99m)
            {
                return BadRequest(
                    "El importe del pedido supera el límite permitido.");
            }

            // Crear el detalle del pedido
            var pedidoDetalle = new PedidoDetalle
            {
                Pedido = pedido,
                IdProducto = producto.IdProducto,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = producto.Precio,
                Subtotal = subtotal
            };

            detalles.Add(pedidoDetalle);

            // Acumular el total del pedido
            pedido.Total += subtotal;
        }

        // Agregar el pedido y sus detalles
        _context.Pedidos.Add(pedido);
        _context.PedidoDetalles.AddRange(detalles);

        // Guardar los cambios en la base de datos
        await _context.SaveChangesAsync();

        await _auditoriaService.CargarResponsablesPedidoAsync(pedido);

        return Created(
            $"/api/pedidos/{pedido.IdPedido}",
            pedido);
    }
    // Consultar los detalles de un pedido
    [HttpGet("{id}/detalles")]
    [Authorize(Policy = "ConsultarPedidos")]
    public async Task<IActionResult> ObtenerDetallesPedido(int id)
    {
        // Verificar que el pedido exista
        var existePedido = await _context.Pedidos
            .AnyAsync(p => p.IdPedido == id);

        if (!existePedido)
        {
            return NotFound("El pedido no existe.");
        }

        // Obtener los productos del pedido
        var detalles = await (
            from detalle in _context.PedidoDetalles
            join producto in _context.Productos
                on detalle.IdProducto equals producto.IdProducto
            where detalle.IdPedido == id
            select new
            {
                detalle.IdPedidoDetalle,
                detalle.IdPedido,
                detalle.IdProducto,
                NombreProducto = producto.Nombre,
                detalle.Cantidad,
                detalle.PrecioUnitario,
                detalle.Subtotal
            }
        ).ToListAsync();

        return Ok(detalles);
    }
    // Enviar un pedido a cocina
    [HttpPut("{id}/cocina")]
    [Authorize(Policy = "GestionPedidos")]
    public async Task<IActionResult> EnviarPedidoACocina(int id)
    {
        // Buscar el pedido
        var pedido = await _context.Pedidos
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        // Verificar que el pedido exista
        if (pedido == null)
        {
            return NotFound("El pedido no existe.");
        }

        // Verificar que el pedido esté pendiente
        if (pedido.Estado != "Pendiente")
        {
            return BadRequest(
                "Solo se pueden enviar a cocina los pedidos pendientes.");
        }

        // Cambiar el estado del pedido
        pedido.Estado = "En cocina";

        // Guardar los cambios en la base de datos
        await _context.SaveChangesAsync();

        await _auditoriaService.CargarResponsablesPedidoAsync(pedido);

        return Ok(pedido);
    }
    // Marcar un pedido como realizado y descontar inventario
    [HttpPut("{id}/realizar")]
    [Authorize(Policy = "GestionCocina")]
    public async Task<IActionResult> RealizarPedido(int id)
    {
        // Obtener el empleado desde el token JWT validado
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int idUsuario) || idUsuario <= 0)
        {
            return Unauthorized("No se pudo identificar al empleado.");
        }

        try
        {
            // Iniciar una transacción con aislamiento serializable
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // Buscar el pedido
            var pedido = await _context.Pedidos
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
            {
                return NotFound("El pedido no existe.");
            }

            // Evitar descuentos duplicados
            if (pedido.InventarioDescontado)
            {
                return BadRequest(
                    "El inventario de este pedido ya fue descontado.");
            }

            // Verificar el estado del pedido
            if (pedido.Estado != "En cocina")
            {
                return BadRequest(
                    "Solo se pueden finalizar los pedidos en cocina.");
            }

            // Obtener los productos del pedido
            var detalles = await _context.PedidoDetalles
                .Where(d => d.IdPedido == id)
                .ToListAsync();

            if (detalles.Count == 0)
            {
                return BadRequest(
                    "El pedido no contiene productos.");
            }

            // Acumular las cantidades necesarias de cada insumo
            var insumosNecesarios = new Dictionary<int, decimal>();

            foreach (var detalle in detalles)
            {
                // Consultar la receta del producto
                var recetas = await _context.RecetaDetalles
                    .Where(r => r.IdProducto == detalle.IdProducto)
                    .ToListAsync();

                if (recetas.Count == 0)
                {
                    return BadRequest(
                        $"El producto {detalle.IdProducto} no tiene receta.");
                }

                foreach (var receta in recetas)
                {
                    decimal cantidadNecesaria =
                        receta.CantidadNecesaria * detalle.Cantidad;

                    if (insumosNecesarios.ContainsKey(receta.IdInsumo))
                    {
                        insumosNecesarios[receta.IdInsumo] +=
                            cantidadNecesaria;
                    }
                    else
                    {
                        insumosNecesarios.Add(
                            receta.IdInsumo, cantidadNecesaria);
                    }
                }
            }

            // Validar y descontar los insumos
            foreach (var requerido in insumosNecesarios.OrderBy(x => x.Key))
            {
                var insumo = await _context.Insumos
                    .FirstOrDefaultAsync(i => i.IdInsumo == requerido.Key);

                if (insumo == null || !insumo.Activo)
                {
                    return BadRequest(
                        $"El insumo {requerido.Key} no está disponible.");
                }

                if (insumo.Existencia < requerido.Value)
                {
                    return BadRequest(
                        $"Existencia insuficiente de {insumo.Nombre}.");
                }

                // Descontar la cantidad utilizada
                insumo.Existencia -= requerido.Value;
            }

            // Actualizar el estado del pedido
            pedido.Estado = "Realizado";
            pedido.FechaRealizado = DateTime.UtcNow;
            pedido.InventarioDescontado = true;
            pedido.IdUsuarioPreparacion = idUsuario;

            // Guardar todos los cambios
            await _context.SaveChangesAsync();

            await _auditoriaService.CargarResponsablesPedidoAsync(pedido);

            // Confirmar la transacción
            await transaccion.CommitAsync();

            return Ok(pedido);
        }
        catch (MySqlException ex)
            when (ex.Number == 1213 || ex.Number == 1205)
        {
            return Conflict(
                "Otro proceso está actualizando los datos. " +
                "Intente realizar el pedido nuevamente.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  (mysqlEx.Number == 1213 || mysqlEx.Number == 1205))
        {
            return Conflict(
                "Otro proceso está actualizando los datos. " +
                "Intente realizar el pedido nuevamente.");
        }
        catch (InvalidOperationException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  (mysqlEx.Number == 1213 || mysqlEx.Number == 1205))
        {
            return Conflict(
                "Otro proceso está actualizando los datos. " +
                "Intente realizar el pedido nuevamente.");
        }
    }
    // Consultar las recetas de los productos de un pedido
    [HttpGet("{id}/recetas")]
    [Authorize(Policy = "GestionCocina")]
    public async Task<IActionResult> ObtenerRecetasPedido(int id)
    {
        // Verificar que el pedido exista
        var pedido = await _context.Pedidos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        if (pedido == null)
        {
            return NotFound("El pedido no existe.");
        }

        // Obtener los productos del pedido
        var productos = await (
            from detalle in _context.PedidoDetalles
            join producto in _context.Productos
                on detalle.IdProducto equals producto.IdProducto
            where detalle.IdPedido == id
            select new
            {
                detalle.IdProducto,
                NombreProducto = producto.Nombre,
                detalle.Cantidad,
                producto.ImagenUrl,
                producto.ModoPreparacion
            }
        ).ToListAsync();

        var resultado = new List<object>();

        // Consultar la receta de cada producto
        foreach (var producto in productos)
        {
            var ingredientes = await (
                from receta in _context.RecetaDetalles
                join insumo in _context.Insumos
                    on receta.IdInsumo equals insumo.IdInsumo
                where receta.IdProducto == producto.IdProducto
                select new
                {
                    receta.IdInsumo,
                    NombreInsumo = insumo.Nombre,
                    insumo.UnidadMedida,
                    CantidadPorUnidad = receta.CantidadNecesaria,
                    CantidadTotal =
                        receta.CantidadNecesaria * producto.Cantidad
                }
            ).ToListAsync();

            resultado.Add(new
            {
                producto.IdProducto,
                producto.NombreProducto,
                producto.Cantidad,
                producto.ImagenUrl,
                producto.ModoPreparacion,
                Ingredientes = ingredientes
            });
        }

        return Ok(new
        {
            pedido.IdPedido,
            pedido.Estado,
            pedido.Observaciones,
            Productos = resultado
        });
    }
}