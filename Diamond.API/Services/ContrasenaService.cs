
using Diamond.API.Models;
using Microsoft.AspNetCore.Identity;

namespace Diamond.API.Services;

public class ContrasenaService
{
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public ContrasenaService()
    {
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    // Generar el hash de la contraseña
    public string GenerarHash(Usuario usuario, string contrasena)
    {
        return _passwordHasher.HashPassword(
            usuario,
            contrasena);
    }

    // Verificar la contraseña del usuario
    public PasswordVerificationResult VerificarContrasena(
        Usuario usuario,
        string contrasena)
    {
        return _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.ContrasenaHash,
            contrasena);
    }
}
