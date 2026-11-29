using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class UsuariosPage : ContentPage
{
    private readonly UsuarioService _usuarioService;

    private List<Usuario> _usuarios = new();

    private bool _procesando;

    public UsuariosPage()
    {
        InitializeComponent();

        _usuarioService = new UsuarioService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();
            return;
        }

        if (!SesionService.TieneRol("Administrador"))
        {
            await DisplayAlertAsync(
                "Acceso denegado",
                "No tienes permisos para administrar usuarios.",
                "Aceptar");

            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("..");
            }

            return;
        }

        await CargarUsuariosAsync();
    }

    // Verificar permisos
    private bool TieneAcceso()
    {
        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();
            return false;
        }

        return SesionService.TieneRol("Administrador");
    }

    // Controlar operaciones simultáneas
    private void CambiarCarga(bool procesando)
    {
        _procesando = procesando;

        IndicadorCarga.IsVisible = procesando;

        IndicadorCarga.IsRunning = procesando;

        BtnRegistrar.IsEnabled = !procesando;

        BtnActualizar.IsEnabled = !procesando;

        ListaUsuarios.IsEnabled = !procesando;
    }

    // Consultar empleados
    private async Task CargarUsuariosAsync()
    {
        if (_procesando || !TieneAcceso())
            return;

        CambiarCarga(true);

        try
        {
            await ConsultarUsuariosAsync();
        }
        catch (HttpRequestException)
        {
            await MostrarMensajeAsync(
                "Error de conexión",
                "No se pudo conectar con la API.");
        }
        catch (TaskCanceledException)
        {
            await MostrarMensajeAsync(
                "Tiempo de espera",
                "La API tardó demasiado en responder.");
        }
        catch (Exception ex)
        {
            await MostrarMensajeAsync(
                "Error",
                ex.Message);
        }
        finally
        {
            CambiarCarga(false);
        }
    }

    // Actualizar la lista
    private async Task ConsultarUsuariosAsync()
    {
        _usuarios = await _usuarioService
            .ObtenerUsuariosAsync();

        FiltrarUsuarios(BuscadorUsuarios.Text);
    }

    // Buscar empleados
    private void FiltrarUsuarios(string? texto)
    {
        string busqueda =
            texto?.Trim() ?? string.Empty;

        var resultado = _usuarios
            .Where(u =>
                string.IsNullOrWhiteSpace(busqueda) ||

                u.NombreCompleto.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                u.NombreUsuario.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                u.RolesTexto.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                (u.Correo?.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase)
                    ?? false))
            .OrderBy(u => u.NombreCompleto)
            .ToList();

        ListaUsuarios.ItemsSource = resultado;

        LblTotalUsuarios.Text =
            $"Empleados: {resultado.Count} de {_usuarios.Count}";
    }

    private void BuscadorUsuarios_TextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        FiltrarUsuarios(e.NewTextValue);
    }

    // Actualizar manualmente
    private async void BtnActualizar_Clicked(
        object? sender,
        EventArgs e)
    {
        await CargarUsuariosAsync();
    }

    // Registrar empleado
    private async void BtnRegistrar_Clicked(
        object? sender,
        EventArgs e)
    {
        if (_procesando || !TieneAcceso())
            return;

        await NavegarAsync(
            nameof(RegistrarUsuarioPage));
    }

    // Modificar empleado
    private async void BtnModificar_Clicked(
        object? sender,
        EventArgs e)
    {
        if (_procesando || !TieneAcceso())
            return;

        if (sender is not Button boton ||
            boton.CommandParameter is not Usuario usuario)
        {
            return;
        }

        await NavegarAsync(
            $"{nameof(RegistrarUsuarioPage)}" +
            $"?IdUsuario={usuario.IdUsuario}");
    }

    // Activar o desactivar una cuenta
    private async void BtnCambiarEstado_Clicked(
        object? sender,
        EventArgs e)
    {
        if (_procesando || !TieneAcceso())
            return;

        if (sender is not Button boton ||
            boton.CommandParameter is not Usuario usuario)
        {
            return;
        }

        CambiarCarga(true);

        try
        {
            bool nuevoEstado = !usuario.Activo;

            string accion = nuevoEstado
                ? "activar"
                : "desactivar";

            bool confirmar = await DisplayAlertAsync(
                "Confirmar operación",
                $"¿Deseas {accion} la cuenta de " +
                $"{usuario.NombreCompleto}?",
                "Sí",
                "Cancelar");

            if (!confirmar || !TieneAcceso())
                return;

            var resultado = await _usuarioService
                .CambiarEstadoAsync(
                    usuario.IdUsuario,
                    nuevoEstado);

            if (!resultado.Exito)
            {
                await MostrarMensajeAsync(
                    "Operación rechazada",
                    resultado.Mensaje);

                return;
            }

            await MostrarMensajeAsync(
                "Operación realizada",
                resultado.Mensaje);

            // Cerrar sesión si modificó su propia cuenta
            if (usuario.IdUsuario ==
                SesionService.UsuarioActual?.IdUsuario)
            {
                SesionService.CerrarSesion();
                return;
            }

            if (TieneAcceso())
            {
                await ConsultarUsuariosAsync();
            }
        }
        catch (HttpRequestException)
        {
            await MostrarMensajeAsync(
                "Error de conexión",
                "No se pudo confirmar la operación. " +
                "Actualiza la lista antes de volver a intentarlo.");
        }
        catch (TaskCanceledException)
        {
            await MostrarMensajeAsync(
                "Tiempo de espera",
                "No se pudo confirmar la operación. " +
                "Actualiza la lista.");
        }
        catch (Exception ex)
        {
            await MostrarMensajeAsync(
                "Error",
                ex.Message);
        }
        finally
        {
            CambiarCarga(false);
        }
    }

    // Restablecer contraseña
    private async void BtnContrasena_Clicked(
        object? sender,
        EventArgs e)
    {
        if (_procesando || !TieneAcceso())
            return;

        if (sender is not Button boton ||
            boton.CommandParameter is not Usuario usuario)
        {
            return;
        }

        await NavegarAsync(
            $"{nameof(RestablecerContrasenaPage)}" +
            $"?IdUsuario={usuario.IdUsuario}");
    }

    // Navegar hacia las pantallas de usuarios
    private async Task NavegarAsync(string ruta)
    {
        if (_procesando || !TieneAcceso())
            return;

        CambiarCarga(true);

        try
        {
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync(ruta);
            }
        }
        catch (Exception ex)
        {
            await MostrarMensajeAsync(
                "Error de navegación",
                ex.Message);
        }
        finally
        {
            CambiarCarga(false);
        }
    }

    // Mostrar mensajes si la sesión sigue activa
    private async Task MostrarMensajeAsync(
        string titulo,
        string mensaje)
    {
        if (!SesionService.SesionActiva ||
            Window == null)
        {
            return;
        }

        await DisplayAlertAsync(
            titulo,
            mensaje,
            "Aceptar");
    }
}