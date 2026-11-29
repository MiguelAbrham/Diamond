using Diamond.Services;

namespace Diamond.Pages;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;

    public LoginPage()
    {
        InitializeComponent();

        _authService = new AuthService();
    }

    private async void IniciarSesion(
        object sender,
        EventArgs e)
    {
        LblMensaje.IsVisible = false;

        string usuario = TxtUsuario.Text?.Trim()
            ?? string.Empty;

        string contrasena = TxtContrasena.Text
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(usuario) ||
            string.IsNullOrWhiteSpace(contrasena))
        {
            MostrarMensaje(
                "Ingresa tu usuario y contraseña.");

            return;
        }

        BtnIniciarSesion.IsEnabled = false;
        TxtUsuario.IsEnabled = false;
        TxtContrasena.IsEnabled = false;

        IndicadorCarga.IsVisible = true;
        IndicadorCarga.IsRunning = true;

        try
        {
            var resultado = await _authService
                .IniciarSesionAsync(usuario, contrasena);

            if (!resultado.Exito)
            {
                MostrarMensaje(resultado.Mensaje);
                return;
            }

            TxtContrasena.Text = string.Empty;

            if (Window != null)
            {
                Window.Page = new AppShell();
            }
        }
        catch (Exception)
        {
            MostrarMensaje(
                "No se pudo completar el inicio de sesión.");
        }
        finally
        {
            BtnIniciarSesion.IsEnabled = true;
            TxtUsuario.IsEnabled = true;
            TxtContrasena.IsEnabled = true;

            IndicadorCarga.IsRunning = false;
            IndicadorCarga.IsVisible = false;
        }
    }

    private void MostrarContrasena(
        object sender,
        CheckedChangedEventArgs e)
    {
        TxtContrasena.IsPassword = !e.Value;
    }

    private void MostrarMensaje(string mensaje)
    {
        LblMensaje.Text = mensaje;
        LblMensaje.IsVisible = true;
    }
}