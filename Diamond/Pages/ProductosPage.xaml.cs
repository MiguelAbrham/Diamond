using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class ProductosPage : ContentPage
{
    private readonly ProductoService _productoService;

    private List<Producto> _productos = new();

    public ProductosPage()
    {
        InitializeComponent();

        _productoService = new ProductoService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarProductos();
    }

    private async Task CargarProductos()
    {
        try
        {
            _productos = await _productoService
                .ObtenerProductosAsync();

            ListaProductos.ItemsSource = _productos;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudieron cargar los productos: "
                + ex.Message,
                "Aceptar");
        }
    }

    // Abrir formulario de registro de productos
    private async void OnRegistrarClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(RegistrarProductoPage));
    }
    // Abrir el formulario para modificar un producto
    private async void ModificarProducto_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is Producto producto)
        {
            await Shell.Current.Navigation.PushAsync(
                new ModificarProductoPage(producto));
        }
    }
    // Abrir la receta del producto seleccionado
    private async void VerReceta_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is Producto producto)
        {
            await Shell.Current.Navigation.PushAsync(
                new RecetasPage(producto));
        }
    }
    // Desactivar un producto
    private async void DesactivarProducto_Clicked(
        object? sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is Producto producto)
        {
            bool confirmar = await DisplayAlertAsync(
                "Desactivar producto",
                $"¿Deseas desactivar el producto {producto.Nombre}?",
                "Sí, desactivar",
                "Cancelar");

            if (!confirmar)
                return;

            try
            {
                boton.IsEnabled = false;

                bool desactivado = await _productoService
                    .DesactivarProductoAsync(producto.IdProducto);

                if (desactivado)
                {
                    await DisplayAlertAsync(
                        "Operación exitosa",
                        "El producto se desactivó correctamente.",
                        "Aceptar");

                    await CargarProductos();
                }
                else
                {
                    await DisplayAlertAsync(
                        "Error",
                        "No se pudo desactivar el producto.",
                        "Aceptar");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Ocurrió un problema: " + ex.Message,
                    "Aceptar");
            }
            finally
            {
                boton.IsEnabled = true;
            }
        }
    }
    // Buscar productos por nombre, descripción o categoría
    private void BuscarProducto_TextChanged(
        object? sender, TextChangedEventArgs e)
    {
        string busqueda = e.NewTextValue?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(busqueda))
        {
            ListaProductos.ItemsSource = _productos;
            return;
        }

        ListaProductos.ItemsSource = _productos
            .Where(p =>
                (p.Nombre ?? "").Contains(
                    busqueda, StringComparison.OrdinalIgnoreCase) ||
                (p.Descripcion ?? "").Contains(
                    busqueda, StringComparison.OrdinalIgnoreCase) ||
                (p.Categoria ?? "").Contains(
                    busqueda, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}