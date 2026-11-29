using Diamond.API.Data;
using Diamond.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Diamond.API.Services;

public class AuditoriaService
{
    private readonly DiamondDbContext _context;

    public AuditoriaService(DiamondDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // CONSULTAR NOMBRES DE EMPLEADOS
    // ==========================================

    private async Task<Dictionary<int, string>>
        ObtenerNombresAsync(IEnumerable<int?> identificadores)
    {
        var ids = identificadores
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (ids.Count == 0)
        {
            return new Dictionary<int, string>();
        }

        return await _context.Usuarios
            .AsNoTracking()
            .Where(u => ids.Contains(u.IdUsuario))
            .Select(u => new
            {
                u.IdUsuario,
                u.NombreCompleto
            })
            .ToDictionaryAsync(
                u => u.IdUsuario,
                u => u.NombreCompleto);
    }

    // Obtener un nombre desde el diccionario
    private static string? ObtenerNombre(
        Dictionary<int, string> nombres,
        int? idUsuario)
    {
        if (!idUsuario.HasValue)
        {
            return null;
        }

        return nombres.TryGetValue(
            idUsuario.Value,
            out var nombre)
                ? nombre
                : null;
    }

    // ==========================================
    // AUDITORÍA DE PEDIDOS
    // ==========================================

    public async Task CargarResponsablesPedidosAsync(
        IEnumerable<Pedido> pedidos)
    {
        var lista = pedidos.ToList();

        if (lista.Count == 0)
        {
            return;
        }

        // Obtener identificadores de los responsables
        var identificadores = lista.SelectMany(p =>
            new int?[]
            {
                p.IdUsuarioRegistro,
                p.IdUsuarioPreparacion
            });

        // Consultar nombres en una sola operación
        var nombres = await ObtenerNombresAsync(
            identificadores);

        // Asignar nombres a cada pedido
        foreach (var pedido in lista)
        {
            pedido.NombreUsuarioRegistro =
                ObtenerNombre(
                    nombres,
                    pedido.IdUsuarioRegistro);

            pedido.NombreUsuarioPreparacion =
                ObtenerNombre(
                    nombres,
                    pedido.IdUsuarioPreparacion);
        }
    }

    // Cargar responsables de un solo pedido
    public async Task CargarResponsablesPedidoAsync(
        Pedido pedido)
    {
        await CargarResponsablesPedidosAsync(
            new[] { pedido });
    }

    // ==========================================
    // AUDITORÍA DE VENTAS
    // ==========================================

    public async Task CargarResponsablesVentasAsync(
        IEnumerable<Venta> ventas)
    {
        var lista = ventas.ToList();

        if (lista.Count == 0)
        {
            return;
        }

        // Obtener identificadores de los cajeros
        var identificadores = lista.Select(v =>
            v.IdUsuarioVenta);

        // Consultar nombres en una sola operación
        var nombres = await ObtenerNombresAsync(
            identificadores);

        // Asignar nombres a cada venta
        foreach (var venta in lista)
        {
            venta.NombreUsuarioVenta =
                ObtenerNombre(
                    nombres,
                    venta.IdUsuarioVenta);
        }
    }

    // Cargar responsable de una sola venta
    public async Task CargarResponsableVentaAsync(
        Venta venta)
    {
        await CargarResponsablesVentasAsync(
            new[] { venta });
    }
}