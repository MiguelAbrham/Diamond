using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class AgregarInsumoRecetaPage : ContentPage
{
    private readonly Producto _producto;
    private readonly InsumoService _insumoService;
    private readonly RecetaService _recetaService;

    public AgregarInsumoRecetaPage(Producto producto)
    {
        InitializeComponent();

        _producto = producto;
        _insumoService = new InsumoService();
        _recetaService = new RecetaService();

        LblProducto.Text = _producto.Nombre;

        PickerInsumos.SelectedIndexChanged +=
            PickerInsumos_SelectedIndexChanged;

        BtnGuardar.Clicked += BtnGuardar_Clicked;
        BtnCancelar.Clicked += BtnCancelar_Clicked;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarInsumosAsync();
    }

    // Consultar los insumos disponibles
    private async Task CargarInsumosAsync()
    {
        try
        {
            var insumos = await _insumoService
                .ObtenerInsumosAsync();

            var receta = await _recetaService
                .ObtenerRecetaPorProductoAsync(
                    _producto.IdProducto);

            // Excluir los insumos que ya están en la receta
            var insumosDisponibles = insumos
                .Where(i => !receta.Any(r =>
                    r.IdInsumo == i.IdInsumo))
                .ToList();

            PickerInsumos.ItemsSource = insumosDisponibles;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudieron cargar los insumos: "
                + ex.Message,
                "Aceptar");
        }
    }

    // Mostrar información del insumo seleccionado
    private void PickerInsumos_SelectedIndexChanged(
        object? sender, EventArgs e)
    {
        if (PickerInsumos.SelectedItem is Insumo insumo)
        {
            LblUnidadMedida.Text =
                $"Unidad de medida: {insumo.UnidadMedida}";

            LblExistencia.Text =
                $"Existencia disponible: " +
                $"{insumo.Existencia:0.###} " +
                $"{insumo.UnidadMedida}";
        }
        else
        {
            LblUnidadMedida.Text = "Unidad de medida: --";
            LblExistencia.Text = "Existencia disponible: --";
        }
    }

    // Guardar el insumo en la receta
    private async void BtnGuardar_Clicked(
        object? sender, EventArgs e)
    {
        if (PickerInsumos.SelectedItem is not Insumo insumo)
        {
            await DisplayAlertAsync(
                "Validación",
                "Debes seleccionar un insumo.",
                "Aceptar");

            return;
        }

        if (!decimal.TryParse(TxtCantidad.Text,
            out decimal cantidad) || cantidad <= 0)
        {
            await DisplayAlertAsync(
                "Validación",
                "Ingresa una cantidad válida mayor a cero.",
                "Aceptar");

            return;
        }

        if (decimal.Round(cantidad, 3) != cantidad)
        {
            await DisplayAlertAsync(
                "Validación",
                "La cantidad debe tener máximo tres decimales.",
                "Aceptar");

            return;
        }

        try
        {
            BtnGuardar.IsEnabled = false;
            BtnCancelar.IsEnabled = false;

            var registrado = await _recetaService
    .RegistrarRecetaDetalleAsync(
        _producto.IdProducto,
        insumo.IdInsumo,
        cantidad);

            if (registrado != null)
            {
                await DisplayAlertAsync(
                    "Registro exitoso",
                    "El insumo se agregó correctamente a la receta.",
                    "Aceptar");

                await Shell.Current.Navigation.PopAsync();
            }
            else
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo agregar el insumo a la receta.",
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
            BtnGuardar.IsEnabled = true;
            BtnCancelar.IsEnabled = true;
        }
    }

    // Regresar a la pantalla de recetas
    private async void BtnCancelar_Clicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PopAsync();
    }
}