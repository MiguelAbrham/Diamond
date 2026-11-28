
using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class ModificarProductoPage : ContentPage
{
    private readonly ProductoService _productoService;

    private readonly Producto _producto;

    public ModificarProductoPage(Producto producto)
    {
        InitializeComponent();

        _productoService = new ProductoService();

        _producto = producto;

        CargarDatos();

        GuardarButton.Clicked += GuardarCambios;
        CancelarButton.Clicked += Cancelar;
    }

    // Cargar los datos actuales del producto
    private void CargarDatos()
    {
        NombreEntry.Text = _producto.Nombre;

        DescripcionEditor.Text = _producto.Descripcion;

        if (!CategoriaPicker.Items.Contains(_producto.Categoria))
        {
            CategoriaPicker.Items.Add(_producto.Categoria);
        }

        CategoriaPicker.SelectedItem = _producto.Categoria;

        PrecioEntry.Text = _producto.Precio.ToString("F2");

        ImagenUrlEntry.Text = _producto.ImagenUrl;

        // Cargar las instrucciones de preparación
        ModoPreparacionEditor.Text = _producto.ModoPreparacion ?? "";
    }

    // Guardar las modificaciones del producto
    private async void GuardarCambios(object? sender, EventArgs e)
    {
        // Validar nombre
        if (string.IsNullOrWhiteSpace(NombreEntry.Text))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Ingresa el nombre del producto.",
                "Aceptar");

            return;
        }

        // Validar categoría
        if (CategoriaPicker.SelectedItem == null)
        {
            await DisplayAlertAsync(
                "Aviso",
                "Selecciona una categoría.",
                "Aceptar");

            return;
        }

        // Validar precio
        if (!decimal.TryParse(PrecioEntry.Text, out decimal precio)
            || precio <= 0)
        {
            await DisplayAlertAsync(
                "Aviso",
                "Ingresa un precio válido mayor a cero.",
                "Aceptar");

            return;
        }

        // Obtener el modo de preparación
        string? modoPreparacion = ModoPreparacionEditor.Text?.Trim();

        // Validar modo de preparación
        if (modoPreparacion != null && modoPreparacion.Length > 3000)
        {
            await DisplayAlertAsync(
                "Aviso",
                "El modo de preparación no puede superar los 3000 caracteres.",
                "Aceptar");

            ModoPreparacionEditor.Focus();

            return;
        }

        // Preparar los datos modificados
        var productoModificado = new Producto
        {
            IdProducto = _producto.IdProducto,
            Nombre = NombreEntry.Text.Trim(),
            Descripcion = DescripcionEditor.Text?.Trim() ?? "",
            Categoria = CategoriaPicker.SelectedItem.ToString()!,
            Precio = precio,
            ImagenUrl = ImagenUrlEntry.Text?.Trim() ?? "",
            ModoPreparacion = string.IsNullOrWhiteSpace(modoPreparacion)
                ? null
                : modoPreparacion,
            Activo = _producto.Activo
        };

        try
        {
            GuardarButton.IsEnabled = false;
            CancelarButton.IsEnabled = false;

            GuardarButton.Text = "Guardando...";

            bool modificado = await _productoService
                .ModificarProductoAsync(productoModificado);

            if (modificado)
            {
                await DisplayAlertAsync(
                    "Modificación exitosa",
                    "El producto se modificó correctamente.",
                    "Aceptar");

                await Shell.Current.Navigation.PopAsync();
            }
            else
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo modificar el producto.",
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
            GuardarButton.IsEnabled = true;
            CancelarButton.IsEnabled = true;

            GuardarButton.Text = "Guardar cambios";
        }
    }

    // Cancelar la modificación
    private async void Cancelar(object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PopAsync();
    }
}
