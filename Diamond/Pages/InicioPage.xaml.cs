using Diamond.Services;

namespace Diamond.Pages;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        ConfigurarMenu();
    }

    // Configurar menú según los roles del empleado
    private void ConfigurarMenu()
    {
        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();
            return;
        }

        var usuario = SesionService.UsuarioActual!;

        LblNombreEmpleado.Text =
            usuario.NombreCompleto;

        LblRoles.Text =
            "Roles: " + string.Join(", ", usuario.Roles);

        bool esAdministrador =
            SesionService.TieneRol("Administrador");

        BtnProductos.IsVisible = esAdministrador;

        BtnInventario.IsVisible = esAdministrador;

        BtnUsuarios.IsVisible = esAdministrador;

        BtnReportes.IsVisible = esAdministrador;

        BtnPedidos.IsVisible =
            SesionService.TieneAlgunRol(
                "Administrador",
                "Mesero");

        BtnCocina.IsVisible =
            SesionService.TieneAlgunRol(
                "Administrador",
                "Cocinero");

        BtnVentas.IsVisible =
            SesionService.TieneAlgunRol(
                "Administrador",
                "Cajero");
    }

    // Verificar permisos
    private async Task<bool> VerificarAccesoAsync(
        params string[] roles)
    {
        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();
            return false;
        }

        if (!SesionService.TieneAlgunRol(roles))
        {
            await DisplayAlertAsync(
                "Acceso denegado",
                "No tienes permisos para acceder a este módulo.",
                "Aceptar");

            return false;
        }

        return true;
    }

    // Productos
    private async void BtnProductos_Clicked(
        object? sender,
        EventArgs e)
    {
        if (!await VerificarAccesoAsync("Administrador"))
            return;

        await Shell.Current.GoToAsync(
            nameof(ProductosPage));
    }

    // Inventario
    private async void BtnInventario_Clicked(
        object? sender,
        EventArgs e)
    {
        if (!await VerificarAccesoAsync("Administrador"))
            return;

        await Shell.Current.GoToAsync(
            nameof(InventarioPage));
    }

    // Pedidos
    private async void BtnPedidos_Clicked(
        object? sender,
        EventArgs e)
    {
        if (!await VerificarAccesoAsync(
            "Administrador",
            "Mesero"))
        {
            return;
        }

        await Shell.Current.GoToAsync(
            nameof(PedidosPage));
    }

    // Cocina
    private async void BtnCocina_Clicked(
        object? sender,
        EventArgs e)
    {
        if (!await VerificarAccesoAsync(
            "Administrador",
            "Cocinero"))
        {
            return;
        }

        await Shell.Current.GoToAsync(
            nameof(CocinaPage));
    }

    // Ventas
    private async void BtnVentas_Clicked(
        object? sender,
        EventArgs e)
    {
        if (!await VerificarAccesoAsync(
            "Administrador",
            "Cajero"))
        {
            return;
        }

        await Shell.Current.GoToAsync(
            nameof(VentasPage));
    }

    // Usuarios
    private async void BtnUsuarios_Clicked(
        object? sender,
        EventArgs e)
    {
        if (!await VerificarAccesoAsync("Administrador"))
            return;

        await Shell.Current.GoToAsync(
            nameof(UsuariosPage));
    }

    // Reportes
    private async void BtnReportes_Clicked(
        object? sender,
        EventArgs e)
    {
        if (!await VerificarAccesoAsync("Administrador"))
            return;

        await DisplayAlertAsync(
            "Reportes",
            "Aquí consultaremos los reportes.",
            "Aceptar");
    }

    // Cerrar sesión
    private async void BtnCerrarSesion_Clicked(
        object? sender,
        EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Cerrar sesión",
            "¿Estás seguro de que deseas cerrar sesión?",
            "Sí",
            "Cancelar");

        if (!confirmar)
            return;

        SesionService.CerrarSesion();
    }
}