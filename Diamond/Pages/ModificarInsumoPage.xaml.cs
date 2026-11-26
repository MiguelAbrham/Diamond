using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class ModificarInsumoPage : ContentPage
{
    private readonly InsumoService _insumoService;
    private readonly Insumo _insumo;

    public ModificarInsumoPage(Insumo insumo)
    {
        InitializeComponent();

        _insumoService = new InsumoService();
        _insumo = insumo;

        CargarDatos();
    }

    // Mostrar los datos del insumo seleccionado
    private void CargarDatos()
    {
        TxtNombre.Text = _insumo.Nombre;
        TxtDescripcion.Text = _insumo.Descripcion;
        TxtUnidadMedida.Text = _insumo.UnidadMedida;
        TxtExistencia.Text = _insumo.Existencia.ToString("0.###");
        TxtStockMinimo.Text = _insumo.StockMinimo.ToString("0.###");
    }

    // Guardar los cambios del insumo
    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNombre.Text))
        {
            await DisplayAlertAsync("Aviso",
                "Ingresa el nombre del insumo.", "Aceptar");
            return;
        }

        if (!decimal.TryParse(TxtStockMinimo.Text,
            out decimal stockMinimo) || stockMinimo < 0)
        {
            await DisplayAlertAsync("Aviso",
                "Ingresa un stock mínimo válido.", "Aceptar");
            return;
        }

        BtnGuardar.IsEnabled = false;

        try
        {
            var insumoActualizado = new Insumo
            {
                IdInsumo = _insumo.IdInsumo,
                Nombre = TxtNombre.Text.Trim(),
                Descripcion = TxtDescripcion.Text?.Trim() ?? "",
                UnidadMedida = _insumo.UnidadMedida,
                Existencia = _insumo.Existencia,
                StockMinimo = stockMinimo,
                Activo = _insumo.Activo
            };

            bool resultado = await _insumoService
                .ModificarInsumoAsync(insumoActualizado);

            if (resultado)
            {
                await DisplayAlertAsync("Éxito",
                    "El insumo se modificó correctamente.",
                    "Aceptar");

                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await DisplayAlertAsync("Error",
                    "No se pudo modificar el insumo.",
                    "Aceptar");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                ex.Message, "Aceptar");
        }
        finally
        {
            BtnGuardar.IsEnabled = true;
        }
    }

    // Regresar al inventario sin guardar cambios
    private async void BtnCancelar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}