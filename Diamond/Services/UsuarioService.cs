using Diamond.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Diamond.Services;

public class UsuarioService
{
    private readonly HttpClient _httpClient;

    public UsuarioService()
    {
        _httpClient = ApiService.Cliente;
    }

    // Consultar todos los usuarios
    public async Task<List<Usuario>> ObtenerUsuariosAsync()
    {
        using var respuesta = await _httpClient
            .GetAsync("api/usuarios");

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                await ObtenerMensajeAsync(respuesta));
        }

        return await respuesta.Content
            .ReadFromJsonAsync<List<Usuario>>()
            ?? new List<Usuario>();
    }

    // Consultar un usuario por ID
    public async Task<Usuario?> ObtenerUsuarioPorIdAsync(int id)
    {
        using var respuesta = await _httpClient
            .GetAsync($"api/usuarios/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                await ObtenerMensajeAsync(respuesta));
        }

        return await respuesta.Content
            .ReadFromJsonAsync<Usuario>();
    }

    // Consultar los roles disponibles
    public async Task<List<Rol>> ObtenerRolesAsync()
    {
        using var respuesta = await _httpClient
            .GetAsync("api/usuarios/roles");

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                await ObtenerMensajeAsync(respuesta));
        }

        return await respuesta.Content
            .ReadFromJsonAsync<List<Rol>>()
            ?? new List<Rol>();
    }

    // Registrar un nuevo empleado
    public async Task<(bool Exito, string Mensaje)>
        RegistrarUsuarioAsync(RegistrarUsuarioRequest solicitud)
    {
        using var respuesta = await _httpClient
            .PostAsJsonAsync("api/usuarios", solicitud);

        if (respuesta.IsSuccessStatusCode)
        {
            return (
                true,
                "El usuario se registró correctamente.");
        }

        return (
            false,
            await ObtenerMensajeAsync(respuesta));
    }

    // Modificar los datos y roles de un empleado
    public async Task<(bool Exito, string Mensaje)>
        ModificarUsuarioAsync(
            int id,
            ModificarUsuarioRequest solicitud)
    {
        using var respuesta = await _httpClient
            .PutAsJsonAsync(
                $"api/usuarios/{id}",
                solicitud);

        if (respuesta.IsSuccessStatusCode)
        {
            return (
                true,
                "El usuario se modificó correctamente.");
        }

        return (
            false,
            await ObtenerMensajeAsync(respuesta));
    }

    // Activar o desactivar un empleado
    public async Task<(bool Exito, string Mensaje)>
        CambiarEstadoAsync(int id, bool activo)
    {
        var solicitud = new CambiarEstadoUsuarioRequest
        {
            Activo = activo
        };

        using var respuesta = await _httpClient
            .PatchAsJsonAsync(
                $"api/usuarios/{id}/estado",
                solicitud);

        if (respuesta.IsSuccessStatusCode)
        {
            string mensaje = activo
                ? "El usuario se activó correctamente."
                : "El usuario se desactivó correctamente.";

            return (true, mensaje);
        }

        return (
            false,
            await ObtenerMensajeAsync(respuesta));
    }

    // Restablecer la contraseña de un empleado
    public async Task<(bool Exito, string Mensaje)>
        RestablecerContrasenaAsync(
            int id,
            string nuevaContrasena)
    {
        var solicitud = new RestablecerContrasenaRequest
        {
            NuevaContrasena = nuevaContrasena
        };

        using var respuesta = await _httpClient
            .PutAsJsonAsync(
                $"api/usuarios/{id}/contrasena",
                solicitud);

        if (respuesta.IsSuccessStatusCode)
        {
            return (
                true,
                "La contraseña se restableció correctamente.");
        }

        return (
            false,
            await ObtenerMensajeAsync(respuesta));
    }

    // Obtener los mensajes de error enviados por la API
    private static async Task<string> ObtenerMensajeAsync(
        HttpResponseMessage respuesta)
    {
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            return "La sesión ha expirado. " +
                   "Inicia sesión nuevamente.";
        }

        if (respuesta.StatusCode == HttpStatusCode.Forbidden)
        {
            return "No tienes permisos para realizar esta operación.";
        }

        string contenido = await respuesta.Content
            .ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(contenido))
        {
            try
            {
                using var documento = JsonDocument.Parse(contenido);

                var raiz = documento.RootElement;

                if (raiz.ValueKind == JsonValueKind.Object)
                {
                    // Mensajes personalizados de la API
                    if (raiz.TryGetProperty(
                        "mensaje", out var mensaje) &&
                        mensaje.ValueKind == JsonValueKind.String)
                    {
                        return mensaje.GetString()
                            ?? "No se pudo completar la operación.";
                    }

                    // Errores de validación de los DTOs
                    if (raiz.TryGetProperty(
                        "errors", out var errores) &&
                        errores.ValueKind == JsonValueKind.Object)
                    {
                        var mensajes = new List<string>();

                        foreach (var error in errores.EnumerateObject())
                        {
                            if (error.Value.ValueKind !=
                                JsonValueKind.Array)
                            {
                                continue;
                            }

                            foreach (var detalle in
                                error.Value.EnumerateArray())
                            {
                                if (detalle.ValueKind ==
                                    JsonValueKind.String)
                                {
                                    mensajes.Add(
                                        detalle.GetString()
                                        ?? string.Empty);
                                }
                            }
                        }

                        if (mensajes.Count > 0)
                        {
                            return string.Join(
                                Environment.NewLine,
                                mensajes);
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // La respuesta no contiene JSON válido.
            }
        }

        return respuesta.StatusCode switch
        {
            HttpStatusCode.BadRequest =>
                "Los datos ingresados no son válidos.",

            HttpStatusCode.NotFound =>
                "El usuario no existe.",

            HttpStatusCode.Conflict =>
                "Existe un conflicto con la información registrada.",

            HttpStatusCode.TooManyRequests =>
                "Demasiadas solicitudes. Intenta más tarde.",

            _ => "No se pudo completar la operación. " +
                 $"Código: {(int)respuesta.StatusCode}."
        };
    }
}