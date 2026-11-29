
using Diamond.API.Data;
using Diamond.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Diamond.API.Services;

public class InicializadorUsuarios
{
    private readonly DiamondDbContext _context;
    private readonly ContrasenaService _contrasenaService;
    private readonly IConfiguration _configuration;

    public InicializadorUsuarios(
        DiamondDbContext context,
        ContrasenaService contrasenaService,
        IConfiguration configuration)
    {
        _context = context;
        _contrasenaService = contrasenaService;
        _configuration = configuration;
    }

    public async Task InicializarAsync()
    {
        // Comprobar si ya existen usuarios
        if (await _context.Usuarios.AnyAsync())
        {
            return;
        }

        // Obtener las credenciales iniciales
        var nombreCompleto =
            _configuration["AdministradorInicial:NombreCompleto"];

        var nombreUsuario =
            _configuration["AdministradorInicial:NombreUsuario"];

        var contrasena =
            _configuration["AdministradorInicial:Contrasena"];

        // Verificar que exista la configuración
        if (string.IsNullOrWhiteSpace(nombreCompleto) ||
            string.IsNullOrWhiteSpace(nombreUsuario) ||
            string.IsNullOrWhiteSpace(contrasena))
        {
            throw new InvalidOperationException(
                "No se configuraron las credenciales del administrador inicial.");
        }

        nombreCompleto = nombreCompleto.Trim();
        nombreUsuario = nombreUsuario.Trim().ToLowerInvariant();

        // Validar los datos
        if (nombreCompleto.Length > 100 ||
            nombreUsuario.Length > 50)
        {
            throw new InvalidOperationException(
                "Los datos del administrador exceden la longitud permitida.");
        }

        if (contrasena.Length < 12 || contrasena.Length > 128)
        {
            throw new InvalidOperationException(
                "La contraseña debe tener entre 12 y 128 caracteres.");
        }

        // Iniciar una transacción
        await using var transaccion =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        // Comprobar nuevamente que no existan usuarios
        if (await _context.Usuarios.AnyAsync())
        {
            return;
        }

        // Buscar el rol Administrador
        var rolAdministrador = await _context.Roles
            .FirstOrDefaultAsync(r =>
                r.Nombre == "Administrador" && r.Activo);

        if (rolAdministrador == null)
        {
            throw new InvalidOperationException(
                "No se encontró el rol Administrador activo.");
        }

        // Crear el usuario
        var usuario = new Usuario
        {
            NombreCompleto = nombreCompleto,
            NombreUsuario = nombreUsuario,
            Activo = true,
            FechaRegistro = DateTime.UtcNow
        };

        // Generar el hash de la contraseña
        usuario.ContrasenaHash =
            _contrasenaService.GenerarHash(
                usuario,
                contrasena);

        // Asignar el rol Administrador
        usuario.UsuarioRoles.Add(new UsuarioRol
        {
            IdRol = rolAdministrador.IdRol,
            Usuario = usuario
        });

        // Guardar el usuario y su rol
        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        await transaccion.CommitAsync();
    }
}
