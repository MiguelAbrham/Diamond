using Diamond.Models;
using Diamond.Services;
using System.Globalization;

namespace Diamond.Pages;

public partial class RecetasPage : ContentPage
{
    private readonly RecetaService _recetaService = new();

    private readonly Producto _producto;

    public RecetasPage(Producto producto)
    {
        InitializeComponent();
        CultureInfo.CurrentCulture = new CultureInfo("es-MX");

        _producto = producto;

        LblNombreProducto.Text = _producto.Nombre;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarRecetaAsync();
    }

    // Consultar los insumos de la receta
    private async Task CargarRecetaAsync()
    {
        try
        {
            var receta = await _recetaService
                .ObtenerRecetaPorProductoAsync(
                    _producto.IdProducto);

            ListaReceta.ItemsSource = receta;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo cargar la receta: " + ex.Message,
                "Aceptar");
        }
    }
    // Abrir formulario para agregar un insumo a la receta
    private async void AgregarInsumo_Clicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(
            new AgregarInsumoRecetaPage(_producto));
    }
    // Abrir el formulario para modificar un insumo
    private async void ModificarInsumo_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is RecetaDetalle recetaDetalle)
        {
            await Shell.Current.Navigation.PushAsync(
                new ModificarInsumoRecetaPage(
                    _producto,
                    recetaDetalle));
        }
    }
    // Eliminar un insumo de la receta
    private async void EliminarInsumo_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is RecetaDetalle detalle)
        {
            bool confirmar = await DisplayAlertAsync(
                "Eliminar insumo",
                "¿Deseas eliminar este insumo de la receta? " +
                "Esto no afectará las existencias del inventario.",
                "Sí, eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            try
            {
                boton.IsEnabled = false;

                await _recetaService
                    .EliminarRecetaDetalleAsync(
                        detalle.IdRecetaDetalle);

                await DisplayAlertAsync(
                    "Operación exitosa",
                    "El insumo se eliminó correctamente de la receta.",
                    "Aceptar");

                await CargarRecetaAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo eliminar el insumo: " +
                    ex.Message,
                    "Aceptar");
            }
            finally
            {
                boton.IsEnabled = true;
            }
        }
    }
}