
using Diamond.API.Data;
using Diamond.API.DTOs;
using Diamond.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "SoloAdministrador")]
public class ReportesController : ControllerBase
{
    private readonly DiamondDbContext _context;

    private readonly ReportePdfService _reportePdfService;

    // Horario de la cafetería: Campeche, México (UTC-6)
    private static readonly TimeSpan HorarioLocal =
        TimeSpan.FromHours(-6);

    public ReportesController(
        DiamondDbContext context,
        ReportePdfService reportePdfService)
    {
        _context = context;

        _reportePdfService = reportePdfService;
    }

    // GET: api/reportes/general
    [HttpGet("general")]
    public async Task<ActionResult<ReporteGeneralDto>>
        ObtenerReporteGeneral(
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFin)
    {
        // Obtener la fecha actual de la cafetería
        DateTime hoyLocal =
            DateTime.UtcNow.Add(HorarioLocal).Date;

        // Por defecto, consultar el mes actual
        DateTime inicio = fechaInicio?.Date ??
            new DateTime(hoyLocal.Year, hoyLocal.Month, 1);

        DateTime fin = fechaFin?.Date ?? hoyLocal;

        // Validar el rango de fechas
        if (inicio > fin)
        {
            return BadRequest(new
            {
                mensaje = "La fecha inicial no puede ser mayor que la fecha final."
            });
        }

        if (inicio.Year < 2000 || fin > hoyLocal)
        {
            return BadRequest(new
            {
                mensaje = "El rango de fechas no es válido."
            });
        }

        if ((fin - inicio).TotalDays > 365)
        {
            return BadRequest(new
            {
                mensaje = "El periodo máximo de consulta es de 366 días."
            });
        }

        // Convertir las fechas locales a UTC
        DateTime inicioUtc = DateTime.SpecifyKind(
            inicio.Subtract(HorarioLocal),
            DateTimeKind.Utc);

        DateTime finUtc = DateTime.SpecifyKind(
            fin.AddDays(1).Subtract(HorarioLocal),
            DateTimeKind.Utc);

        // Consultar las ventas del periodo
        var ventas = await _context.Ventas
            .AsNoTracking()
            .Where(v =>
                v.FechaVenta >= inicioUtc &&
                v.FechaVenta < finUtc)
            .ToListAsync();

        // Consultar los pedidos registrados durante el periodo
        var pedidosRegistrados = await _context.Pedidos
            .AsNoTracking()
            .Where(p =>
                p.FechaPedido >= inicioUtc &&
                p.FechaPedido < finUtc)
            .ToListAsync();

        // Consultar los pedidos preparados durante el periodo
        var pedidosPreparados = await _context.Pedidos
            .AsNoTracking()
            .Where(p =>
                p.FechaRealizado.HasValue &&
                p.FechaRealizado.Value >= inicioUtc &&
                p.FechaRealizado.Value < finUtc &&
                p.InventarioDescontado)
            .ToListAsync();

        // Consultar únicamente los productos de pedidos cobrados
        var detallesVendidos = await
            (
                from detalle in _context.PedidoDetalles.AsNoTracking()

                join venta in _context.Ventas.AsNoTracking()
                    on detalle.IdPedido equals venta.IdPedido

                join producto in _context.Productos.AsNoTracking()
                    on detalle.IdProducto equals producto.IdProducto

                where venta.FechaVenta >= inicioUtc &&
                      venta.FechaVenta < finUtc

                select new
                {
                    detalle.IdProducto,
                    NombreProducto = producto.Nombre,
                    detalle.Cantidad,
                    detalle.Subtotal
                }
            )
            .ToListAsync();

        // Consultar empleados activos e inactivos
        // para conservar la información histórica
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Select(u => new
            {
                u.IdUsuario,
                u.NombreCompleto
            })
            .ToListAsync();

        // Consultar los insumos con existencias bajas
        var insumosStockBajo = await _context.Insumos
            .AsNoTracking()
            .Where(i =>
                i.Activo &&
                i.Existencia <= i.StockMinimo)
            .OrderBy(i => i.Nombre)
            .Select(i => new InsumoStockBajoDto
            {
                IdInsumo = i.IdInsumo,

                NombreInsumo = i.Nombre,

                UnidadMedida = i.UnidadMedida,

                Existencia = i.Existencia,

                StockMinimo = i.StockMinimo,

                CantidadFaltante =
                    i.StockMinimo - i.Existencia
            })
            .ToListAsync();

        // Calcular los ingresos totales
        decimal totalIngresos =
            ventas.Sum(v => v.Total);

        int totalVentas = ventas.Count;

        int totalPedidos = pedidosRegistrados.Count;

        int totalProductosVendidos =
            detallesVendidos.Sum(d => d.Cantidad);

        // Calcular el promedio de ingresos por venta
        decimal promedioPorVenta = totalVentas > 0
            ? Math.Round(totalIngresos / totalVentas, 2)
            : 0;

        // Agrupar las ventas por fecha local
        var ventasAgrupadas = ventas
            .GroupBy(v =>
                v.FechaVenta.Add(HorarioLocal).Date)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => new VentaPorDiaDto
                {
                    Fecha = grupo.Key,

                    CantidadVentas = grupo.Count(),

                    TotalIngresos =
                        grupo.Sum(v => v.Total)
                });

        // Incluir los días que no tuvieron ventas
        var ventasPorDia = new List<VentaPorDiaDto>();

        for (DateTime fecha = inicio;
             fecha <= fin;
             fecha = fecha.AddDays(1))
        {
            if (ventasAgrupadas.TryGetValue(
                fecha, out var ventaDia))
            {
                ventasPorDia.Add(ventaDia);
            }
            else
            {
                ventasPorDia.Add(new VentaPorDiaDto
                {
                    Fecha = fecha,

                    CantidadVentas = 0,

                    TotalIngresos = 0
                });
            }
        }

        // Calcular las ventas por método de pago
        var ventasPorMetodo = ventas
            .GroupBy(v => v.MetodoPago)
            .Select(grupo => new VentaPorMetodoDto
            {
                MetodoPago = grupo.Key,

                CantidadVentas = grupo.Count(),

                TotalIngresos =
                    grupo.Sum(v => v.Total),

                Porcentaje = totalVentas > 0
                    ? Math.Round(
                        (decimal)grupo.Count() /
                        totalVentas * 100, 2)
                    : 0
            })
            .OrderByDescending(v => v.CantidadVentas)
            .ToList();

        // Calcular los 10 productos más vendidos
        var productosMasVendidos = detallesVendidos
            .GroupBy(d => new
            {
                d.IdProducto,
                d.NombreProducto
            })
            .Select(grupo => new ProductoVendidoDto
            {
                IdProducto = grupo.Key.IdProducto,

                NombreProducto = grupo.Key.NombreProducto,

                CantidadVendida =
                    grupo.Sum(d => d.Cantidad),

                TotalIngresos =
                    grupo.Sum(d => d.Subtotal)
            })
            .OrderByDescending(p => p.CantidadVendida)
            .ThenByDescending(p => p.TotalIngresos)
            .Take(10)
            .ToList();

        // Crear un diccionario para consultar nombres
        var nombresUsuarios = usuarios.ToDictionary(
            u => u.IdUsuario,
            u => u.NombreCompleto);

        // Crear un diccionario para la actividad
        // El identificador 0 representa registros sin responsable
        var actividad =
            new Dictionary<int, ActividadEmpleadoDto>();

        // Obtener o crear el registro de actividad
        ActividadEmpleadoDto ObtenerActividad(int? idUsuario)
        {
            int clave = idUsuario ?? 0;

            if (!actividad.TryGetValue(
                clave, out var empleado))
            {
                string nombre;

                if (!idUsuario.HasValue)
                {
                    nombre = "Sin registro";
                }
                else if (nombresUsuarios.TryGetValue(
                    idUsuario.Value,
                    out var nombreEncontrado))
                {
                    nombre = nombreEncontrado;
                }
                else
                {
                    nombre = $"Empleado #{idUsuario.Value}";
                }

                empleado = new ActividadEmpleadoDto
                {
                    IdUsuario = idUsuario,

                    NombreCompleto = nombre,

                    PedidosRegistrados = 0,

                    PedidosPreparados = 0,

                    VentasRealizadas = 0,

                    TotalVentas = 0
                };

                actividad[clave] = empleado;
            }

            return empleado;
        }

        // Contabilizar los pedidos registrados
        foreach (var pedido in pedidosRegistrados)
        {
            var empleado = ObtenerActividad(
                pedido.IdUsuarioRegistro);

            empleado.PedidosRegistrados++;
        }

        // Contabilizar los pedidos preparados
        foreach (var pedido in pedidosPreparados)
        {
            var empleado = ObtenerActividad(
                pedido.IdUsuarioPreparacion);

            empleado.PedidosPreparados++;
        }

        // Contabilizar las ventas realizadas
        foreach (var venta in ventas)
        {
            var empleado = ObtenerActividad(
                venta.IdUsuarioVenta);

            empleado.VentasRealizadas++;

            empleado.TotalVentas += venta.Total;
        }

        // Ordenar la actividad de los empleados
        var actividadEmpleados = actividad.Values
            .OrderBy(e => !e.IdUsuario.HasValue)
            .ThenByDescending(e =>
                e.PedidosRegistrados +
                e.PedidosPreparados +
                e.VentasRealizadas)
            .ThenBy(e => e.NombreCompleto)
            .ToList();

        // Construir el reporte general
        var reporte = new ReporteGeneralDto
        {
            FechaInicio = inicio,

            FechaFin = fin,

            TotalIngresos = totalIngresos,

            TotalVentas = totalVentas,

            TotalPedidos = totalPedidos,

            TotalProductosVendidos =
                totalProductosVendidos,

            TotalInsumosStockBajo =
                insumosStockBajo.Count,

            PromedioPorVenta = promedioPorVenta,

            VentasPorDia = ventasPorDia,

            VentasPorMetodo = ventasPorMetodo,

            ProductosMasVendidos =
                productosMasVendidos,

            ActividadEmpleados = actividadEmpleados,

            InsumosStockBajo = insumosStockBajo
        };

        return Ok(reporte);
    }

    // GET: api/reportes/pdf
    [HttpGet("pdf")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ExportarReportePdf(
        [FromQuery] DateTime? fechaInicio,
        [FromQuery] DateTime? fechaFin)
    {
        // Obtener el identificador del administrador
        // directamente desde el token JWT
        string? identificador = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(
                identificador,
                out int idUsuario) ||
            idUsuario <= 0)
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al administrador."
            });
        }

        // Obtener el nombre actual del administrador
        // directamente desde la base de datos
        var administrador = await _context.Usuarios
            .AsNoTracking()
            .Where(u =>
                u.IdUsuario == idUsuario &&
                u.Activo)
            .Select(u => new
            {
                u.IdUsuario,
                u.NombreCompleto
            })
            .FirstOrDefaultAsync();

        if (administrador == null)
        {
            return Unauthorized(new
            {
                mensaje = "El administrador no existe o está desactivado."
            });
        }

        // Reutilizar las consultas y validaciones
        // del reporte general
        var resultado = await ObtenerReporteGeneral(
            fechaInicio,
            fechaFin);

        // Obtener el reporte generado
        ReporteGeneralDto? reporte = resultado.Value;

        if (resultado.Result is OkObjectResult respuesta)
        {
            reporte = respuesta.Value as ReporteGeneralDto;
        }
        else if (resultado.Result != null)
        {
            // Devolver el error original de validación
            return resultado.Result;
        }

        if (reporte == null)
        {
            return StatusCode(500, new
            {
                mensaje = "No se pudo obtener la información del reporte."
            });
        }

        try
        {
            // Generar el documento PDF
            byte[] archivoPdf =
                _reportePdfService.GenerarReporte(
                    reporte,
                    administrador.NombreCompleto);

            if (archivoPdf.Length == 0)
            {
                return StatusCode(500, new
                {
                    mensaje = "No se pudo generar el documento PDF."
                });
            }

            // Crear el nombre automático del archivo
            string nombreArchivo =
                $"Diamond_Reporte_" +
                $"{reporte.FechaInicio:yyyy-MM-dd}_" +
                $"{reporte.FechaFin:yyyy-MM-dd}.pdf";

            // Entregar el documento PDF
            return File(
                archivoPdf,
                "application/pdf",
                nombreArchivo);
        }
        catch (Exception ex)
        {
            // Registrar el error en el servidor
            var logger = HttpContext.RequestServices
                .GetRequiredService<
                    ILogger<ReportesController>>();

            logger.LogError(
                ex,
                "Error al generar el reporte PDF del usuario {IdUsuario}",
                idUsuario);

            // No exponer información interna al cliente
            return StatusCode(500, new
            {
                mensaje = "Ocurrió un error al generar el reporte PDF."
            });
        }
    }
}
