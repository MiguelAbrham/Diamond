
namespace Diamond.Pages;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    private async void BtnProductos_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ProductosPage));
    }

    private async void BtnInventario_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(InventarioPage));
    }

    private async void BtnPedidos_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(PedidosPage));
    }

    private async void BtnCocina_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CocinaPage));
    }

    private async void BtnVentas_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Ventas",
            "Aquí registraremos las ventas.", "Aceptar");
    }

    private async void BtnUsuarios_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Usuarios",
            "Aquí administraremos los usuarios.", "Aceptar");
    }

    private async void BtnReportes_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Reportes",
            "Aquí consultaremos los reportes.", "Aceptar");
    }
}
