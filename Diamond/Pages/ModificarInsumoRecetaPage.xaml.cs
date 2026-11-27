using Diamond.Models;
using Diamond.Services;
using System.Globalization;

namespace Diamond.Pages;

public partial class ModificarInsumoRecetaPage : ContentPage
{
    private readonly Producto _producto;
    private readonly RecetaDetalle _recetaDetalle;
    private readonly RecetaService _recetaService;

    public ModificarInsumoRecetaPage(
        Producto producto,
        RecetaDetalle recetaDetalle)
    {
        InitializeComponent();

        _producto = producto;
        _recetaDetalle = recetaDetalle;
        _recetaService = new RecetaService();

        CargarDatos();

        BtnGuardar.Clicked += BtnGuardar_Clicked;
        BtnCancelar.Clicked += BtnCancelar_Clicked;
    }

    // Mostrar los datos actuales del insumo
    private void CargarDatos()
    {
        LblProducto.Text = _producto.Nombre;

        LblInsumo.Text =
            _recetaDetalle.Insumo?.Nombre ?? "Sin nombre";

        LblUnidadMedida.Text =
            _recetaDetalle.Insumo?.UnidadMedida ?? "";

        string cantidadActual = _recetaDetalle
            .CantidadNecesaria.ToString(
                "F2", CultureInfo.InvariantCulture);

        LblCantidadActual.Text =
            $"{cantidadActual} {LblUnidadMedida.Text}";

        TxtCantidad.Text = _recetaDetalle
            .CantidadNecesaria.ToString(
                "0.00#", CultureInfo.InvariantCulture);
    }

    // Guardar la nueva cantidad del insumo
    private async void BtnGuardar_Clicked(
        object? sender, EventArgs e)
    {
        string textoCantidad =
            TxtCantidad.Text?.Trim() ?? "";

        // Validar la cantidad ingresada
        if (!decimal.TryParse(
                textoCantidad,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal cantidad) ||
            cantidad <= 0)
        {
            await DisplayAlertAsync(
                "Cantidad incorrecta",
                "Ingresa una cantidad mayor que cero. " +
                "Utiliza un punto para los decimales.",
                "Aceptar");

            return;
        }

        // Validar la precisión de la cantidad
        if (decimal.Round(cantidad, 3) != cantidad ||
            cantidad > 999999999.999m)
        {
            await DisplayAlertAsync(
                "Cantidad incorrecta",
                "La cantidad excede el límite permitido " +
                "o contiene más de tres decimales.",
                "Aceptar");

            return;
        }

        // Comprobar si existen cambios
        if (cantidad == _recetaDetalle.CantidadNecesaria)
        {
            await DisplayAlertAsync(
                "Sin cambios",
                "La cantidad ingresada es igual a la actual.",
                "Aceptar");

            return;
        }

        // Confirmar la modificación
        bool confirmar = await DisplayAlertAsync(
            "Confirmar modificación",
            $"¿Deseas actualizar la cantidad de " +
            $"{LblInsumo.Text} a " +
            $"{cantidad.ToString("0.00#", CultureInfo.InvariantCulture)} " +
            $"{LblUnidadMedida.Text}?",
            "Sí, modificar",
            "Cancelar");

        if (!confirmar)
            return;

        try
        {
            BtnGuardar.IsEnabled = false;
            BtnCancelar.IsEnabled = false;

            await _recetaService.ModificarRecetaDetalleAsync(
                _recetaDetalle.IdRecetaDetalle,
                cantidad);

            await DisplayAlertAsync(
                "Modificación exitosa",
                "La cantidad del insumo se actualizó correctamente.",
                "Aceptar");

            await Shell.Current.Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo modificar el insumo: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            BtnGuardar.IsEnabled = true;
            BtnCancelar.IsEnabled = true;
        }
    }

    // Regresar sin guardar cambios
    private async void BtnCancelar_Clicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PopAsync();
    }
}