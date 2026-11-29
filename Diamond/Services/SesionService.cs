using Diamond.Models;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace Diamond.Services;

public static class SesionService
{
    private const string ClaveSesion = "diamond_sesion";

    public static event Action? SesionFinalizada;

    public static LoginResponse? UsuarioActual
    {
        get;
        private set;
    }

    public static bool SesionActiva =>
        UsuarioActual != null &&
        !string.IsNullOrWhiteSpace(UsuarioActual.Token) &&
        UsuarioActual.FechaExpiracion.ToUniversalTime()
            > DateTime.UtcNow;

    public static async Task GuardarSesionAsync(
        LoginResponse usuario)
    {
        string json = JsonSerializer.Serialize(usuario);

        await SecureStorage.Default.SetAsync(
            ClaveSesion, json);

        UsuarioActual = usuario;
    }

    public static async Task<bool> RecuperarSesionAsync()
    {
        try
        {
            string? json = await SecureStorage.Default
                .GetAsync(ClaveSesion);

            if (string.IsNullOrWhiteSpace(json))
            {
                CerrarSesion();
                return false;
            }

            UsuarioActual =
                JsonSerializer.Deserialize<LoginResponse>(json);

            if (!SesionActiva)
            {
                CerrarSesion();
                return false;
            }

            return true;
        }
        catch
        {
            CerrarSesion();
            return false;
        }
    }

    public static string? ObtenerToken()
    {
        return SesionActiva
            ? UsuarioActual?.Token
            : null;
    }

    public static bool TieneRol(string rol)
    {
        return SesionActiva &&
               UsuarioActual!.Roles.Contains(
                   rol,
                   StringComparer.OrdinalIgnoreCase);
    }

    public static bool TieneAlgunRol(
        params string[] roles)
    {
        return roles.Any(rol => TieneRol(rol));
    }

    public static void CerrarSesion()
    {
        UsuarioActual = null;

        try
        {
            SecureStorage.Default.Remove(ClaveSesion);
        }
        finally
        {
            SesionFinalizada?.Invoke();
        }
    }
}