using Diamond.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Diamond.API.Services;

public class ValidadorTokenService
{
    private readonly DiamondDbContext _context;

    public ValidadorTokenService(DiamondDbContext context)
    {
        _context = context;
    }

    public async Task ValidarAsync(
        TokenValidatedContext context)
    {
        // Obtener la identidad del token
        var principal = context.Principal;

        if (principal == null)
        {
            context.Fail("Token no válido.");
            return;
        }

        // Obtener el identificador del usuario
        var idUsuarioClaim = principal
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(idUsuarioClaim, out int idUsuario))
        {
            context.Fail("Identificador de usuario no válido.");
            return;
        }

        // Obtener la versión de seguridad del token
        var versionClaim = principal
            .FindFirst("VersionSeguridad")?.Value;

        if (!int.TryParse(versionClaim, out int versionToken) ||
            versionToken <= 0)
        {
            context.Fail("La versión de seguridad no es válida.");
            return;
        }

        // Consultar el usuario y sus roles actuales
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.UsuarioRoles)
            .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(
                u => u.IdUsuario == idUsuario,
                context.HttpContext.RequestAborted);

        // Verificar que el usuario exista y esté activo
        if (usuario == null || !usuario.Activo)
        {
            context.Fail("La cuenta no está disponible.");
            return;
        }

        // Comparar la versión de seguridad
        if (usuario.VersionSeguridad != versionToken)
        {
            context.Fail(
                "La sesión ha sido revocada. " +
                "Inicia sesión nuevamente.");

            return;
        }

        // Obtener los roles activos en MySQL
        var rolesActuales = usuario.UsuarioRoles
            .Where(ur => ur.Rol.Activo)
            .Select(ur => ur.Rol.Nombre)
            .ToHashSet(StringComparer.Ordinal);

        // Verificar que tenga roles activos
        if (rolesActuales.Count == 0)
        {
            context.Fail("El usuario no tiene roles activos.");
            return;
        }

        // Obtener los roles almacenados en el token
        var rolesToken = principal
            .FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.Ordinal);

        // Comparar los roles actuales con los del token
        if (!rolesActuales.SetEquals(rolesToken))
        {
            context.Fail(
                "Los permisos del usuario han cambiado.");
            return;
        }

        // Verificar el nombre de usuario
        var nombreUsuarioToken = principal
            .FindFirst(ClaimTypes.Name)?.Value;

        if (nombreUsuarioToken != usuario.NombreUsuario)
        {
            context.Fail(
                "La información del usuario ha cambiado.");
            return;
        }
    }
}