
using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class RegistrarInsumoPage : ContentPage
{
    private readonly InsumoService _insumoService;

    public RegistrarInsumoPage()
    {
        InitializeComponent();

        _insumoService = new InsumoService();
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        // Validar el nombre
        if (string.IsNullOrWhiteSpace(TxtNombre.Text))
        {
            await DisplayAlertAsync("Aviso",
                "Ingresa el nombre del insumo.", "Aceptar");

            return;
        }

        // Validar la unidad de medida
        if (PickerUnidadMedida.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Aviso",
                "Selecciona una unidad de medida.", "Aceptar");

            return;
        }

        // Validar la existencia inicial
        if (!decimal.TryParse(TxtExistencia.Text, out decimal existencia)
            || existencia < 0
            || existencia > 999999999.999m
            || decimal.Round(existencia, 3) != existencia)
        {
            await DisplayAlertAsync("Aviso",
                "Ingresa una existencia válida con máximo 3 decimales.",
                "Aceptar");

            return;
        }

        // Validar el stock mínimo
        if (!decimal.TryParse(TxtStockMinimo.Text, out decimal stockMinimo)
            || stockMinimo < 0
            || stockMinimo > 999999999.999m
            || decimal.Round(stockMinimo, 3) != stockMinimo)
        {
            await DisplayAlertAsync("Aviso",
                "Ingresa un stock mínimo válido con máximo 3 decimales.",
                "Aceptar");

            return;
        }

        // Crear el objeto insumo
        var insumo = new Insumo
        {
            Nombre = TxtNombre.Text.Trim(),
            Descripcion = TxtDescripcion.Text?.Trim() ?? "",
            UnidadMedida = PickerUnidadMedida.SelectedItem?.ToString() ?? "",
            Existencia = existencia,
            StockMinimo = stockMinimo,
            Activo = true
        };

        // Evitar registros duplicados por presionar varias veces
        BtnGuardar.IsEnabled = false;
        BtnCancelar.IsEnabled = false;

        try
        {
            bool registrado = await _insumoService
                .RegistrarInsumoAsync(insumo);

            if (registrado)
            {
                await DisplayAlertAsync("Registro exitoso",
                    "El insumo se registró correctamente.",
                    "Aceptar");

                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await DisplayAlertAsync("Error",
                    "No se pudo registrar el insumo.",
                    "Aceptar");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                $"Ocurrió un problema: {ex.Message}",
                "Aceptar");
        }
        finally
        {
            BtnGuardar.IsEnabled = true;
            BtnCancelar.IsEnabled = true;
        }
    }

    private async void BtnCancelar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
