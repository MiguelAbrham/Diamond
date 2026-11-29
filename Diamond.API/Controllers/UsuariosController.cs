using Diamond.API.Data;
using Diamond.API.DTOs;
using Diamond.API.Models;
using Diamond.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System.Data;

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

        return Ok(
            usuarios.Select(ConvertirRespuesta).ToList());
    }

    // Consultar un usuario por ID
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

    // Consultar los roles disponibles
    [HttpGet("roles")]
    public async Task<ActionResult<List<RolResponse>>>
        ObtenerRoles()
    {
        var roles = await _context.Roles
            .AsNoTracking()
            .Where(r => r.Activo)
            .OrderBy(r => r.IdRol)
            .Select(r => new RolResponse
            {
                IdRol = r.IdRol,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion
            })
            .ToListAsync();

        return Ok(roles);
    }

    // Registrar un nuevo usuario
    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>>
        RegistrarUsuario(RegistrarUsuarioRequest solicitud)
    {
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

        if (string.IsNullOrWhiteSpace(nombreCompleto))
        {
            return BadRequest(new
            {
                mensaje = "El nombre completo es obligatorio."
            });
        }

        if (!NombreUsuarioValido(nombreUsuario))
        {
            return BadRequest(new
            {
                mensaje = "El nombre de usuario debe tener " +
                          "entre 3 y 50 caracteres y no contener espacios."
            });
        }

        if (!ContrasenaValida(solicitud.Contrasena))
        {
            return BadRequest(new
            {
                mensaje = "La contraseña debe tener " +
                          "entre 12 y 128 caracteres."
            });
        }

        bool existeUsuario = await _context.Usuarios
            .AnyAsync(u => u.NombreUsuario == nombreUsuario);

        if (existeUsuario)
        {
            return Conflict(new
            {
                mensaje = "El nombre de usuario ya está registrado."
            });
        }

        var roles = await BuscarRolesAsync(solicitud.IdRoles);

        if (roles == null)
        {
            return BadRequest(new
            {
                mensaje = "Debe seleccionar roles activos y válidos."
            });
        }

        var usuario = new Usuario
        {
            NombreCompleto = nombreCompleto,
            NombreUsuario = nombreUsuario,
            Correo = correo,
            Activo = true,
            FechaRegistro = DateTime.UtcNow,
            VersionSeguridad = 1
        };

        usuario.ContrasenaHash =
            _contrasenaService.GenerarHash(
                usuario,
                solicitud.Contrasena);

        foreach (var rol in roles)
        {
            usuario.UsuarioRoles.Add(new UsuarioRol
            {
                Usuario = usuario,
                IdRol = rol.IdRol,
                Rol = rol
            });
        }

        _context.Usuarios.Add(usuario);

        try
        {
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

        return CreatedAtAction(
            nameof(ObtenerUsuario),
            new { id = usuario.IdUsuario },
            ConvertirRespuesta(usuario));
    }

    // Modificar información y roles
    [HttpPut("{id:int}")]
    public async Task<ActionResult<UsuarioResponse>>
        ModificarUsuario(
            int id,
            ModificarUsuarioRequest solicitud)
    {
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

        if (string.IsNullOrWhiteSpace(nombreCompleto))
        {
            return BadRequest(new
            {
                mensaje = "El nombre completo es obligatorio."
            });
        }

        if (!NombreUsuarioValido(nombreUsuario))
        {
            return BadRequest(new
            {
                mensaje = "El nombre de usuario no es válido."
            });
        }

        try
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var usuario = await _context.Usuarios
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

            bool nombreDuplicado = await _context.Usuarios
                .AnyAsync(u =>
                    u.NombreUsuario == nombreUsuario &&
                    u.IdUsuario != id);

            if (nombreDuplicado)
            {
                return Conflict(new
                {
                    mensaje = "El nombre de usuario ya está registrado."
                });
            }

            var roles =
                await BuscarRolesAsync(solicitud.IdRoles);

            if (roles == null)
            {
                return BadRequest(new
                {
                    mensaje = "Debe seleccionar roles activos y válidos."
                });
            }

            bool conservaAdministrador = roles.Any(
                r => r.Nombre == "Administrador" && r.Activo);

            if (usuario.Activo &&
                EsAdministrador(usuario) &&
                !conservaAdministrador)
            {
                if (!await ExisteOtroAdministradorAsync(id))
                {
                    return Conflict(new
                    {
                        mensaje = "No puedes quitar el rol al " +
                                  "último administrador activo."
                    });
                }
            }

            var rolesNuevos = roles
                .Select(r => r.IdRol)
                .ToHashSet();

            var rolesActuales = usuario.UsuarioRoles
                .Select(ur => ur.IdRol)
                .ToHashSet();

            bool hayCambios =
                usuario.NombreCompleto != nombreCompleto ||
                usuario.NombreUsuario != nombreUsuario ||
                usuario.Correo != correo ||
                !rolesActuales.SetEquals(rolesNuevos);

            if (!hayCambios)
            {
                return Ok(ConvertirRespuesta(usuario));
            }

            usuario.NombreCompleto = nombreCompleto;
            usuario.NombreUsuario = nombreUsuario;
            usuario.Correo = correo;

            // Eliminar únicamente los roles retirados
            var rolesEliminar = usuario.UsuarioRoles
                .Where(ur => !rolesNuevos.Contains(ur.IdRol))
                .ToList();

            foreach (var usuarioRol in rolesEliminar)
            {
                usuario.UsuarioRoles.Remove(usuarioRol);
                _context.UsuarioRoles.Remove(usuarioRol);
            }

            // Agregar únicamente los roles nuevos
            foreach (var rol in roles)
            {
                if (!rolesActuales.Contains(rol.IdRol))
                {
                    usuario.UsuarioRoles.Add(new UsuarioRol
                    {
                        Usuario = usuario,
                        IdUsuario = usuario.IdUsuario,
                        IdRol = rol.IdRol,
                        Rol = rol
                    });
                }
            }

            // Invalidar los tokens anteriores
            usuario.VersionSeguridad++;

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return Ok(ConvertirRespuesta(usuario));
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new
            {
                mensaje = "El usuario fue modificado por otra " +
                          "persona. Actualiza e intenta nuevamente."
            });
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  mysqlEx.Number == 1062)
        {
            return Conflict(new
            {
                mensaje = "Existe información duplicada."
            });
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  (mysqlEx.Number == 1213 ||
                   mysqlEx.Number == 1205))
        {
            return ConflictoConcurrente();
        }
        catch (MySqlException ex)
            when (ex.Number == 1213 || ex.Number == 1205)
        {
            return ConflictoConcurrente();
        }
    }

    // Activar o desactivar un usuario
    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult<UsuarioResponse>>
        CambiarEstado(
            int id,
            CambiarEstadoUsuarioRequest solicitud)
    {
        if (!solicitud.Activo.HasValue)
        {
            return BadRequest(new
            {
                mensaje = "Debe indicar el estado del usuario."
            });
        }

        try
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var usuario = await _context.Usuarios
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

            bool nuevoEstado = solicitud.Activo.Value;

            if (usuario.Activo == nuevoEstado)
            {
                return Ok(ConvertirRespuesta(usuario));
            }

            if (!nuevoEstado && EsAdministrador(usuario))
            {
                if (!await ExisteOtroAdministradorAsync(id))
                {
                    return Conflict(new
                    {
                        mensaje = "No puedes desactivar al " +
                                  "último administrador activo."
                    });
                }
            }

            if (nuevoEstado &&
                !usuario.UsuarioRoles.Any(ur => ur.Rol.Activo))
            {
                return BadRequest(new
                {
                    mensaje = "El usuario debe tener al menos " +
                              "un rol activo."
                });
            }

            usuario.Activo = nuevoEstado;

            // Invalidar sesiones anteriores
            usuario.VersionSeguridad++;

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return Ok(ConvertirRespuesta(usuario));
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConflictoConcurrente();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  (mysqlEx.Number == 1213 ||
                   mysqlEx.Number == 1205))
        {
            return ConflictoConcurrente();
        }
        catch (MySqlException ex)
            when (ex.Number == 1213 || ex.Number == 1205)
        {
            return ConflictoConcurrente();
        }
    }

    // Restablecer la contraseña
    [HttpPut("{id:int}/contrasena")]
    public async Task<IActionResult>
        RestablecerContrasena(
            int id,
            RestablecerContrasenaRequest solicitud)
    {
        if (!ContrasenaValida(solicitud.NuevaContrasena))
        {
            return BadRequest(new
            {
                mensaje = "La contraseña debe tener " +
                          "entre 12 y 128 caracteres."
            });
        }

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "El usuario no existe."
            });
        }

        usuario.ContrasenaHash =
            _contrasenaService.GenerarHash(
                usuario,
                solicitud.NuevaContrasena);

        // Invalidar todos los tokens anteriores
        usuario.VersionSeguridad++;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConflictoConcurrente();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException mysqlEx &&
                  (mysqlEx.Number == 1213 ||
                   mysqlEx.Number == 1205))
        {
            return ConflictoConcurrente();
        }

        return Ok(new
        {
            mensaje = "La contraseña se restableció correctamente."
        });
    }

    // Buscar roles activos y válidos
    private async Task<List<Rol>?> BuscarRolesAsync(
        List<int> idRoles)
    {
        if (idRoles == null)
            return null;

        var ids = idRoles.Distinct().ToList();

        if (ids.Count == 0 || ids.Any(id => id <= 0))
            return null;

        var roles = await _context.Roles
            .Where(r => ids.Contains(r.IdRol) && r.Activo)
            .ToListAsync();

        return roles.Count == ids.Count
            ? roles
            : null;
    }

    // Verificar si el usuario es administrador
    private static bool EsAdministrador(Usuario usuario)
    {
        return usuario.UsuarioRoles.Any(ur =>
            ur.Rol.Nombre == "Administrador" &&
            ur.Rol.Activo);
    }

    // Verificar que exista otro administrador activo
    private async Task<bool> ExisteOtroAdministradorAsync(
        int idUsuario)
    {
        return await _context.Usuarios.AnyAsync(u =>
            u.IdUsuario != idUsuario &&
            u.Activo &&
            u.UsuarioRoles.Any(ur =>
                ur.Rol.Nombre == "Administrador" &&
                ur.Rol.Activo));
    }

    // Validar nombre de usuario
    private static bool NombreUsuarioValido(string nombre)
    {
        return nombre.Length >= 3 &&
               nombre.Length <= 50 &&
               !nombre.Any(char.IsWhiteSpace);
    }

    // Validar contraseña
    private static bool ContrasenaValida(string contrasena)
    {
        return !string.IsNullOrWhiteSpace(contrasena) &&
               contrasena.Length >= 12 &&
               contrasena.Length <= 128;
    }

    // Respuesta ante operaciones simultáneas
    private ConflictObjectResult ConflictoConcurrente()
    {
        return Conflict(new
        {
            mensaje = "Existe otra operación sobre los usuarios. " +
                      "Actualiza la información e intenta nuevamente."
        });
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