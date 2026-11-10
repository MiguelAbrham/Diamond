
namespace Diamond.Pages;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    private async void BtnProductos_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Productos",
            "Aquí administraremos los productos.", "Aceptar");
    }

    private async void BtnInventario_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Inventario",
            "Aquí controlaremos el inventario.", "Aceptar");
    }

    private async void BtnPedidos_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Pedidos",
            "Aquí registraremos los pedidos.", "Aceptar");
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
