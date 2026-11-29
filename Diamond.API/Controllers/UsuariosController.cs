
using Diamond.API.Data;
using Diamond.API.DTOs;
using Diamond.API.Models;
using Diamond.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "SoloAdministrador")]
public class UsuariosController : ControllerBase
{
    private readonly DiamondDbContext _context;
    private readonly ContrasenaService _contrasenaService;

    public UsuariosController(
        DiamondDbContext context,
        ContrasenaService contrasenaService)
    {
        _context = context;
        _contrasenaService = contrasenaService;
    }

    // Consultar todos los usuarios
    [HttpGet]
    public async Task<ActionResult<List<UsuarioResponse>>>
        ObtenerUsuarios()
    {
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.UsuarioRoles)
            .ThenInclude(ur => ur.Rol)
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync();

        var respuesta = usuarios
            .Select(ConvertirRespuesta)
            .ToList();

        return Ok(respuesta);
    }

    // Consultar un usuario por su ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioResponse>>
        ObtenerUsuario(int id)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.UsuarioRoles)
            .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "El usuario no existe."
            });
        }

        return Ok(ConvertirRespuesta(usuario));
    }

    // Registrar un nuevo usuario
    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>>
        RegistrarUsuario(RegistrarUsuarioRequest solicitud)
    {
        // Normalizar los datos
        string nombreCompleto =
            solicitud.NombreCompleto.Trim();

        string nombreUsuario =
            solicitud.NombreUsuario
                .Trim()
                .ToLowerInvariant();

        string? correo =
            string.IsNullOrWhiteSpace(solicitud.Correo)
                ? null
                : solicitud.Correo.Trim();

        // Validar el nombre completo
        if (string.IsNullOrWhiteSpace(nombreCompleto))
        {
            return BadRequest(new
            {
                mensaje = "El nombre completo es obligatorio."
            });
        }

        // Validar el nombre de usuario
        if (nombreUsuario.Length < 3 ||
            nombreUsuario.Length > 50 ||
            nombreUsuario.Any(char.IsWhiteSpace))
        {
            return BadRequest(new
            {
                mensaje = "El nombre de usuario debe tener " +
                          "entre 3 y 50 caracteres y no contener espacios."
            });
        }

        // Validar la contraseña
        if (string.IsNullOrWhiteSpace(solicitud.Contrasena) ||
            solicitud.Contrasena.Length < 12 ||
            solicitud.Contrasena.Length > 128)
        {
            return BadRequest(new
            {
                mensaje = "La contraseña debe tener " +
                          "entre 12 y 128 caracteres."
            });
        }

        // Verificar que el usuario no exista
        var existeUsuario = await _context.Usuarios
            .AnyAsync(u =>
                u.NombreUsuario == nombreUsuario);

        if (existeUsuario)
        {
            return Conflict(new
            {
                mensaje = "El nombre de usuario ya está registrado."
            });
        }

        // Eliminar roles repetidos
        var idRoles = solicitud.IdRoles
            .Distinct()
            .ToList();

        if (idRoles.Count == 0 ||
            idRoles.Any(id => id <= 0))
        {
            return BadRequest(new
            {
                mensaje = "Debe seleccionar roles válidos."
            });
        }

        // Buscar los roles activos
        var roles = await _context.Roles
            .Where(r =>
                idRoles.Contains(r.IdRol) &&
                r.Activo)
            .ToListAsync();

        // Verificar que todos los roles sean válidos
        if (roles.Count != idRoles.Count)
        {
            return BadRequest(new
            {
                mensaje = "Uno o varios roles no existen " +
                          "o están desactivados."
            });
        }

        // Crear el usuario
        var usuario = new Usuario
        {
            NombreCompleto = nombreCompleto,
            NombreUsuario = nombreUsuario,
            Correo = correo,
            Activo = true,
            FechaRegistro = DateTime.UtcNow
        };

        // Generar el hash de la contraseña
        usuario.ContrasenaHash =
            _contrasenaService.GenerarHash(
                usuario,
                solicitud.Contrasena);

        // Asignar los roles seleccionados
        foreach (var rol in roles)
        {
            usuario.UsuarioRoles.Add(new UsuarioRol
            {
                Usuario = usuario,
                IdRol = rol.IdRol,
                Rol = rol
            });
        }

        // Agregar el usuario a la base de datos
        _context.Usuarios.Add(usuario);

        try
        {
            // Guardar el usuario y sus roles
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  mysqlEx.Number == 1062)
        {
            return Conflict(new
            {
                mensaje = "El nombre de usuario ya está registrado."
            });
        }

        // Devolver únicamente información segura
        var respuesta = ConvertirRespuesta(usuario);

        return CreatedAtAction(
            nameof(ObtenerUsuario),
            new { id = usuario.IdUsuario },
            respuesta);
    }

    // Convertir el modelo a una respuesta segura
    private static UsuarioResponse ConvertirRespuesta(
        Usuario usuario)
    {
        return new UsuarioResponse
        {
            IdUsuario = usuario.IdUsuario,

            NombreCompleto = usuario.NombreCompleto,

            NombreUsuario = usuario.NombreUsuario,

            Correo = usuario.Correo,

            Activo = usuario.Activo,

            FechaRegistro = usuario.FechaRegistro,

            IdRoles = usuario.UsuarioRoles
                .Select(ur => ur.IdRol)
                .OrderBy(id => id)
                .ToList(),

            Roles = usuario.UsuarioRoles
                .OrderBy(ur => ur.IdRol)
                .Select(ur => ur.Rol.Nombre)
                .ToList()
        };
    }
}
