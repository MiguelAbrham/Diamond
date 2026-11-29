using Diamond.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Diamond.API.Services;

public class TokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerarToken(Usuario usuario)
    {
        // Obtener la configuración JWT
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "No se encontró la clave JWT.");

        var jwtIssuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "No se encontró el emisor JWT.");

        var jwtAudience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "No se encontró la audiencia JWT.");

        var expirationMinutes =
            _configuration.GetValue<int>(
                "Jwt:ExpirationMinutes", 480);

        if (expirationMinutes <= 0)
        {
            throw new InvalidOperationException(
                "La duración del token no es válida.");
        }

        // Convertir la clave secreta
        var keyBytes = Convert.FromBase64String(jwtKey);

        var securityKey = new SymmetricSecurityKey(keyBytes);

        // Configurar la firma del token
        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // Información del usuario
        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.IdUsuario.ToString()),

            new Claim(
                ClaimTypes.Name,
                usuario.NombreUsuario),

            new Claim(
                "NombreCompleto",
                usuario.NombreCompleto),

            new Claim(
                "VersionSeguridad",
                usuario.VersionSeguridad.ToString()),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        // Obtener los roles activos del usuario
        var roles = usuario.UsuarioRoles
            .Where(ur => ur.Rol.Activo)
            .Select(ur => ur.Rol.Nombre)
            .Distinct();

        // Agregar todos los roles al token
        foreach (var rol in roles)
        {
            claims.Add(
                new Claim(ClaimTypes.Role, rol));
        }

        var fechaActual = DateTime.UtcNow;

        // Crear el token JWT
        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            notBefore: fechaActual,
            expires: fechaActual.AddMinutes(expirationMinutes),
            signingCredentials: credentials);

        // Convertir el token a texto
        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}