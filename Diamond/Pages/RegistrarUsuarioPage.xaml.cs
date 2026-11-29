using Diamond.Models;
using Diamond.Services;
using System.ComponentModel.DataAnnotations;

namespace Diamond.Pages;

[QueryProperty(nameof(IdUsuario), "IdUsuario")]
public partial class RegistrarUsuarioPage : ContentPage
{
    private readonly UsuarioService _usuarioService;

    private List<Rol> _roles = new();

    private bool _procesando;

    private bool _datosCargados;

    public int IdUsuario { get; set; }

    private bool EsModificacion => IdUsuario > 0;

    public RegistrarUsuarioPage()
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
            await CargarDatosAsync();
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

    // Configurar la pantalla
    private async Task CargarDatosAsync()
    {
        CambiarCarga(true);

        LblMensaje.IsVisible = false;

        try
        {
            _roles = await _usuarioService
                .ObtenerRolesAsync();

            if (_roles.Count == 0)
            {
                MostrarMensaje(
                    "No existen roles disponibles.");

                return;
            }

            if (EsModificacion)
            {
                Title = "Modificar empleado";

                LblTitulo.Text = "Modificar empleado";

                LblDescripcion.Text =
                    "Actualiza los datos y permisos del empleado.";

                BtnGuardar.Text = "Guardar cambios";

                PanelContrasena.IsVisible = false;

                var usuario = await _usuarioService
                    .ObtenerUsuarioPorIdAsync(IdUsuario);

                if (usuario == null)
                {
                    MostrarMensaje(
                        "El empleado no existe.");

                    return;
                }

                TxtNombreCompleto.Text =
                    usuario.NombreCompleto;

                TxtNombreUsuario.Text =
                    usuario.NombreUsuario;

                TxtCorreo.Text = usuario.Correo;

                foreach (var rol in _roles)
                {
                    rol.Seleccionado =
                        usuario.IdRoles.Contains(rol.IdRol);
                }
            }
            else
            {
                Title = "Registrar empleado";

                LblTitulo.Text = "Registrar empleado";

                BtnGuardar.Text = "Registrar empleado";

                PanelContrasena.IsVisible = true;
            }

            BindableLayout.SetItemsSource(
                ListaRoles,
                _roles);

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

    // Registrar o modificar empleado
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

        string nombreCompleto =
            TxtNombreCompleto.Text?.Trim()
            ?? string.Empty;

        string nombreUsuario =
            TxtNombreUsuario.Text?.Trim()
                .ToLowerInvariant()
            ?? string.Empty;

        string? correo =
            string.IsNullOrWhiteSpace(TxtCorreo.Text)
                ? null
                : TxtCorreo.Text.Trim();

        string contrasena =
            TxtContrasena.Text ?? string.Empty;

        string confirmarContrasena =
            TxtConfirmarContrasena.Text ?? string.Empty;

        var idRoles = _roles
            .Where(r => r.Seleccionado)
            .Select(r => r.IdRol)
            .ToList();

        // Validar nombre completo
        if (string.IsNullOrWhiteSpace(nombreCompleto))
        {
            MostrarMensaje(
                "Ingresa el nombre completo.");

            return;
        }

        // Validar nombre de usuario
        if (nombreUsuario.Length < 3 ||
            nombreUsuario.Length > 50 ||
            nombreUsuario.Any(char.IsWhiteSpace))
        {
            MostrarMensaje(
                "El nombre de usuario debe tener entre " +
                "3 y 50 caracteres y no contener espacios.");

            return;
        }

        // Validar correo
        if (correo != null &&
            !new EmailAddressAttribute().IsValid(correo))
        {
            MostrarMensaje(
                "Ingresa un correo electrónico válido.");

            return;
        }

        // Validar roles
        if (idRoles.Count == 0)
        {
            MostrarMensaje(
                "Selecciona al menos un rol.");

            return;
        }

        // Validar contraseña solo durante el registro
        if (!EsModificacion)
        {
            if (string.IsNullOrWhiteSpace(contrasena) ||
                contrasena.Length < 12 ||
                contrasena.Length > 128)
            {
                MostrarMensaje(
                    "La contraseña debe tener entre " +
                    "12 y 128 caracteres.");

                return;
            }

            if (contrasena != confirmarContrasena)
            {
                MostrarMensaje(
                    "Las contraseñas no coinciden.");

                return;
            }
        }

        CambiarCarga(true);

        try
        {
            string accion = EsModificacion
                ? "guardar los cambios"
                : "registrar al empleado";

            bool confirmar = await DisplayAlertAsync(
                "Confirmar operación",
                $"¿Deseas {accion}?",
                "Sí",
                "Cancelar");

            if (!confirmar || !TieneAcceso())
                return;

            (bool Exito, string Mensaje) resultado;

            if (EsModificacion)
            {
                var solicitud =
                    new ModificarUsuarioRequest
                    {
                        NombreCompleto = nombreCompleto,
                        NombreUsuario = nombreUsuario,
                        Correo = correo,
                        IdRoles = idRoles
                    };

                resultado = await _usuarioService
                    .ModificarUsuarioAsync(
                        IdUsuario,
                        solicitud);
            }
            else
            {
                var solicitud =
                    new RegistrarUsuarioRequest
                    {
                        NombreCompleto = nombreCompleto,
                        NombreUsuario = nombreUsuario,
                        Correo = correo,
                        Contrasena = contrasena,
                        IdRoles = idRoles
                    };

                resultado = await _usuarioService
                    .RegistrarUsuarioAsync(solicitud);
            }

            if (!resultado.Exito)
            {
                MostrarMensaje(resultado.Mensaje);
                return;
            }

            // Limpiar las contraseñas
            TxtContrasena.Text = string.Empty;

            TxtConfirmarContrasena.Text = string.Empty;

            if (!SesionService.SesionActiva ||
                Window == null)
            {
                return;
            }

            await DisplayAlertAsync(
                "Operación realizada",
                resultado.Mensaje,
                "Aceptar");

            // Si el administrador modifica su propia
            // cuenta, solicitar un nuevo inicio de sesión.
            if (EsModificacion &&
                IdUsuario ==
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
            MostrarMensaje(
                "No se pudo confirmar la operación. " +
                "Regresa y consulta la lista de empleados " +
                "antes de volver a intentarlo.");
        }
        catch (TaskCanceledException)
        {
            MostrarMensaje(
                "La API tardó demasiado en responder. " +
                "Verifica la lista de empleados antes " +
                "de volver a intentarlo.");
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

    // Mostrar u ocultar contraseñas
    private void MostrarContrasena_CheckedChanged(
        object sender,
        CheckedChangedEventArgs e)
    {
        TxtContrasena.IsPassword = !e.Value;

        TxtConfirmarContrasena.IsPassword = !e.Value;
    }

    // Cancelar operación
    private async void BtnCancelar_Clicked(
        object sender,
        EventArgs e)
    {
        if (_procesando)
            return;

        TxtContrasena.Text = string.Empty;

        TxtConfirmarContrasena.Text = string.Empty;

        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("..");
        }
    }

    // Controlar estado de carga
    private void CambiarCarga(bool procesando)
    {
        _procesando = procesando;

        IndicadorCarga.IsVisible = procesando;

        IndicadorCarga.IsRunning = procesando;

        BtnGuardar.IsEnabled =
            !procesando && _datosCargados;

        BtnCancelar.IsEnabled = !procesando;

        TxtNombreCompleto.IsEnabled = !procesando;

        TxtNombreUsuario.IsEnabled = !procesando;

        TxtCorreo.IsEnabled = !procesando;

        PanelContrasena.IsEnabled = !procesando;

        ListaRoles.IsEnabled = !procesando;
    }

    // Mostrar mensajes de validación
    private void MostrarMensaje(string mensaje)
    {
        if (!SesionService.SesionActiva)
            return;

        LblMensaje.Text = mensaje;

        LblMensaje.IsVisible = true;
    }
}