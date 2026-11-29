using Diamond.Services;

namespace Diamond.Pages;

[QueryProperty(nameof(IdUsuario), "IdUsuario")]
public partial class RestablecerContrasenaPage : ContentPage
{
    private readonly UsuarioService _usuarioService;

    private bool _procesando;

    private bool _datosCargados;

    public int IdUsuario { get; set; }

    public RestablecerContrasenaPage()
    {
        InitializeComponent();

        _usuarioService = new UsuarioService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!TieneAcceso())
            return;

        if (!_datosCargados && !_procesando)
        {
            await CargarEmpleadoAsync();
        }
    }

    // Verificar sesión y permisos
    private bool TieneAcceso()
    {
        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();
            return false;
        }

        return SesionService.TieneRol("Administrador");
    }

    // Consultar los datos del empleado
    private async Task CargarEmpleadoAsync()
    {
        if (IdUsuario <= 0)
        {
            MostrarMensaje(
                "El identificador del empleado no es válido.");

            return;
        }

        CambiarCarga(true);

        LblMensaje.IsVisible = false;

        try
        {
            var usuario = await _usuarioService
                .ObtenerUsuarioPorIdAsync(IdUsuario);

            if (usuario == null)
            {
                MostrarMensaje(
                    "El empleado no existe.");

                return;
            }

            LblNombreEmpleado.Text =
                usuario.NombreCompleto;

            LblNombreUsuario.Text =
                $"Usuario: {usuario.NombreUsuario}";

            _datosCargados = true;
        }
        catch (HttpRequestException)
        {
            MostrarMensaje(
                "No se pudo conectar con la API.");
        }
        catch (TaskCanceledException)
        {
            MostrarMensaje(
                "La API tardó demasiado en responder.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
        finally
        {
            CambiarCarga(false);
        }
    }

    // Restablecer contraseña
    private async void BtnGuardar_Clicked(
        object sender,
        EventArgs e)
    {
        if (_procesando ||
            !_datosCargados ||
            !TieneAcceso())
        {
            return;
        }

        LblMensaje.IsVisible = false;

        string nuevaContrasena =
            TxtNuevaContrasena.Text ?? string.Empty;

        string confirmarContrasena =
            TxtConfirmarContrasena.Text ?? string.Empty;

        // Validar contraseña
        if (string.IsNullOrWhiteSpace(nuevaContrasena) ||
            nuevaContrasena.Length < 12 ||
            nuevaContrasena.Length > 128)
        {
            MostrarMensaje(
                "La contraseña debe tener entre " +
                "12 y 128 caracteres.");

            return;
        }

        // Verificar que las contraseñas coincidan
        if (nuevaContrasena != confirmarContrasena)
        {
            MostrarMensaje(
                "Las contraseñas no coinciden.");

            return;
        }

        CambiarCarga(true);

        try
        {
            bool confirmar = await DisplayAlertAsync(
                "Confirmar operación",
                $"¿Deseas restablecer la contraseña de " +
                $"{LblNombreEmpleado.Text}?\n\n" +
                "Sus sesiones anteriores serán invalidadas.",
                "Sí",
                "Cancelar");

            if (!confirmar || !TieneAcceso())
                return;

            var resultado = await _usuarioService
                .RestablecerContrasenaAsync(
                    IdUsuario,
                    nuevaContrasena);

            if (!resultado.Exito)
            {
                MostrarMensaje(resultado.Mensaje);
                return;
            }

            LimpiarContrasenas();

            if (!SesionService.SesionActiva ||
                Window == null)
            {
                return;
            }

            await DisplayAlertAsync(
                "Operación realizada",
                resultado.Mensaje,
                "Aceptar");

            // Si el administrador cambia su propia
            // contraseña, cerrar su sesión.
            if (IdUsuario ==
                SesionService.UsuarioActual?.IdUsuario)
            {
                SesionService.CerrarSesion();
                return;
            }

            if (TieneAcceso() &&
                Shell.Current != null)
            {
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (HttpRequestException)
        {
            LimpiarContrasenas();

            MostrarMensaje(
                "No se pudo confirmar el cambio de contraseña. " +
                "Verifica si la nueva contraseña funciona " +
                "antes de repetir la operación.");
        }
        catch (TaskCanceledException)
        {
            LimpiarContrasenas();

            MostrarMensaje(
                "La API tardó demasiado en responder. " +
                "Verifica si la contraseña fue modificada.");
        }
        catch (Exception ex)
        {
            MostrarMensaje(ex.Message);
        }
        finally
        {
            CambiarCarga(false);
        }
    }

    // Mostrar u ocultar contraseña
    private void MostrarContrasena_CheckedChanged(
        object sender,
        CheckedChangedEventArgs e)
    {
        TxtNuevaContrasena.IsPassword = !e.Value;

        TxtConfirmarContrasena.IsPassword = !e.Value;
    }

    // Cancelar operación
    private async void BtnCancelar_Clicked(
        object sender,
        EventArgs e)
    {
        if (_procesando)
            return;

        LimpiarContrasenas();

        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("..");
        }
    }

    // Limpiar los campos de contraseña
    private void LimpiarContrasenas()
    {
        TxtNuevaContrasena.Text = string.Empty;

        TxtConfirmarContrasena.Text = string.Empty;
    }

    protected override void OnDisappearing()
    {
        LimpiarContrasenas();

        base.OnDisappearing();
    }

    // Controlar el estado de carga
    private void CambiarCarga(bool procesando)
    {
        _procesando = procesando;

        IndicadorCarga.IsVisible = procesando;

        IndicadorCarga.IsRunning = procesando;

        BtnGuardar.IsEnabled =
            !procesando && _datosCargados;

        BtnCancelar.IsEnabled = !procesando;

        TxtNuevaContrasena.IsEnabled = !procesando;

        TxtConfirmarContrasena.IsEnabled = !procesando;
    }

    // Mostrar errores
    private void MostrarMensaje(string mensaje)
    {
        if (!SesionService.SesionActiva)
            return;

        LblMensaje.Text = mensaje;

        LblMensaje.IsVisible = true;
    }
}