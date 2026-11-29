
using Diamond.API.Data;
using Diamond.API.DTOs;
using Diamond.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.RateLimiting;

namespace Diamond.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly DiamondDbContext _context;
    private readonly ContrasenaService _contrasenaService;
    private readonly TokenService _tokenService;

    public AuthController(
        DiamondDbContext context,
        ContrasenaService contrasenaService,
        TokenService tokenService)
    {
        _context = context;
        _contrasenaService = contrasenaService;
        _tokenService = tokenService;
    }

    // POST: api/auth/login
    [AllowAnonymous]
    [EnableRateLimiting("LoginPolicy")]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request)
    {
        // Normalizar el nombre de usuario
        var nombreUsuario = request.NombreUsuario
            .Trim()
            .ToLowerInvariant();

        // Buscar al usuario y cargar sus roles
        var usuario = await _context.Usuarios
            .Include(u => u.UsuarioRoles)
            .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u =>
                u.NombreUsuario == nombreUsuario);

        // Verificar que el usuario exista y esté activo
        if (usuario == null || !usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "Usuario o contraseña incorrectos."
            });
        }

        // Verificar la contraseña
        var resultado = _contrasenaService
            .VerificarContrasena(
                usuario,
                request.Contrasena);

        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                mensaje = "Usuario o contraseña incorrectos."
            });
        }

        // Obtener únicamente los roles activos
        var roles = usuario.UsuarioRoles
            .Where(ur => ur.Rol.Activo)
            .Select(ur => ur.Rol.Nombre)
            .Distinct()
            .ToList();

        // Verificar que tenga roles activos
        if (roles.Count == 0)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    mensaje = "El usuario no tiene roles activos."
                });
        }

        // Actualizar el hash si es necesario
        if (resultado ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.ContrasenaHash =
                _contrasenaService.GenerarHash(
                    usuario,
                    request.Contrasena);

            await _context.SaveChangesAsync();
        }

        // Generar el token JWT
        var token = _tokenService.GenerarToken(usuario);

        // Obtener la fecha de expiración del token
        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(token);

        // Preparar la respuesta
        var respuesta = new LoginResponse
        {
            IdUsuario = usuario.IdUsuario,
            NombreCompleto = usuario.NombreCompleto,
            NombreUsuario = usuario.NombreUsuario,
            Roles = roles,
            Token = token,
            FechaExpiracion = jwt.ValidTo
        };

        // Evitar almacenar la respuesta en caché
        Response.Headers["Cache-Control"] = "no-store";
        Response.Headers["Pragma"] = "no-cache";

        return Ok(respuesta);
    }
}
