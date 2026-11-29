using Diamond.Models;
using System.Net;
using System.Net.Http.Json;

namespace Diamond.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public AuthService()
    {
        _httpClient = ApiService.Cliente;
    }

    public async Task<(bool Exito, string Mensaje)> IniciarSesionAsync(
        string nombreUsuario,
        string contrasena)
    {
        try
        {
            var solicitud = new LoginRequest
            {
                NombreUsuario = nombreUsuario.Trim(),
                Contrasena = contrasena
            };

            using var respuesta = await _httpClient
                .PostAsJsonAsync("api/auth/login", solicitud);

            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "Usuario o contraseña incorrectos, o cuenta desactivada.");
            }

            if (respuesta.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "El usuario no tiene roles activos.");
            }

            if (respuesta.StatusCode == HttpStatusCode.TooManyRequests)
            {
                return (false, "Demasiados intentos. Espera un minuto.");
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                return (false, "No se pudo iniciar sesión.");
            }

            var usuario = await respuesta.Content
                .ReadFromJsonAsync<LoginResponse>();

            if (usuario == null ||
                string.IsNullOrWhiteSpace(usuario.Token) ||
                usuario.Roles == null ||
                usuario.Roles.Count == 0 ||
                usuario.FechaExpiracion.ToUniversalTime() <= DateTime.UtcNow)
            {
                return (false, "La respuesta de autenticación no es válida.");
            }

            await SesionService.GuardarSesionAsync(usuario);

            return (true, "Inicio de sesión correcto.");
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo conectar con el servidor.");
        }
        catch (TaskCanceledException)
        {
            return (false, "El servidor tardó demasiado en responder.");
        }
        catch (Exception)
        {
            return (false, "Ocurrió un error al iniciar sesión.");
        }
    }

    public void CerrarSesion()
    {
        SesionService.CerrarSesion();
    }
}