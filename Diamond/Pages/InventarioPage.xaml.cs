using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class InventarioPage : ContentPage
{
    private readonly InsumoService _insumoService;

    private List<Insumo> _insumos = new();

    private bool _cargando;
    private bool _registrandoEntrada;

    public InventarioPage()
    {
        InitializeComponent();

        _insumoService = new InsumoService();
    }

    // Cargar los insumos al abrir la pantalla
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarInsumosAsync();
    }

    // Consultar los insumos desde la API
    private async Task CargarInsumosAsync()
    {
        if (_cargando)
            return;

        _cargando = true;

        try
        {
            _insumos = await _insumoService
                .ObtenerInsumosAsync();

            FiltrarInsumos(BuscarInsumo.Text);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudieron cargar los insumos: "
                + ex.Message,
                "Aceptar");
        }
        finally
        {
            _cargando = false;
        }
    }

    // Buscar insumos
    private void BuscarInsumo_TextChanged(
        object? sender, TextChangedEventArgs e)
    {
        FiltrarInsumos(e.NewTextValue);
    }

    // Filtrar la lista de insumos
    private void FiltrarInsumos(string? texto)
    {
        string busqueda = texto?.Trim() ?? "";

        ListaInsumos.ItemsSource = _insumos
            .Where(i =>
                (i.Nombre ?? "").Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                (i.Descripcion ?? "").Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||

                (i.UnidadMedida ?? "").Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    private async void BtnRegistrarInsumo_Clicked(
    object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(RegistrarInsumoPage));
    }
    // Abrir el formulario para modificar un insumo
    private async void BtnModificar_Clicked(object sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is Insumo insumo)
        {
            await Navigation.PushAsync(
                new ModificarInsumoPage(insumo));
        }
    }
    // Registrar entrada de un insumo
    private async void BtnEntrada_Clicked(
        object sender, EventArgs e)
    {
        if (_registrandoEntrada)
            return;

        if (sender is not Button boton ||
            boton.CommandParameter is not Insumo insumo)
        {
            return;
        }

        _registrandoEntrada = true;
        boton.IsEnabled = false;

        try
        {
            string? resultado = await DisplayPromptAsync(
                "Registrar entrada",
                $"Ingresa la cantidad de {insumo.Nombre} " +
                $"que deseas agregar ({insumo.UnidadMedida}).",
                "Registrar",
                "Cancelar",
                placeholder: "Cantidad",
                keyboard: Keyboard.Numeric);

            if (resultado == null)
                return;

            if (!decimal.TryParse(resultado, out decimal cantidad)
                || cantidad <= 0)
            {
                await DisplayAlertAsync(
                    "Cantidad inválida",
                    "Ingresa una cantidad mayor que cero.",
                    "Aceptar");

                return;
            }

            bool registrado = await _insumoService
                .RegistrarEntradaAsync(
                    insumo.IdInsumo, cantidad);

            if (registrado)
            {
                await CargarInsumosAsync();

                await DisplayAlertAsync(
                    "Entrada registrada",
                    $"Se agregaron {cantidad} " +
                    $"{insumo.UnidadMedida} de " +
                    $"{insumo.Nombre} al inventario.",
                    "Aceptar");
            }
            else
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo registrar la entrada.",
                    "Aceptar");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo confirmar la entrada. " +
                "Consulta las existencias antes de volver " +
                "a intentarlo. " + ex.Message,
                "Aceptar");
        }
        finally
        {
            _registrandoEntrada = false;
            boton.IsEnabled = true;
        }
    }
    // Desactivar un insumo
    private async void BtnDesactivar_Clicked(
        object sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is Insumo insumo)
        {
            bool confirmar = await DisplayAlertAsync(
                "Desactivar insumo",
                $"¿Deseas desactivar {insumo.Nombre}?",
                "Sí, desactivar",
                "Cancelar");

            if (!confirmar)
                return;

            boton.IsEnabled = false;

            try
            {
                bool resultado = await _insumoService
                    .DesactivarInsumoAsync(insumo.IdInsumo);

                if (resultado)
                {
                    await DisplayAlertAsync(
                        "Correcto",
                        "El insumo se desactivó correctamente.",
                        "Aceptar");

                    await CargarInsumosAsync();
                }
                else
                {
                    await DisplayAlertAsync(
                        "Aviso",
                        "No se pudo desactivar el insumo. " +
                        "Es posible que pertenezca a una receta activa.",
                        "Aceptar");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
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