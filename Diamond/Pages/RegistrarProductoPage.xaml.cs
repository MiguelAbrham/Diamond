
using Diamond.Models;
using Diamond.Services;

namespace Diamond.Pages;

public partial class RegistrarProductoPage : ContentPage
{
    private readonly ProductoService _productoService;

    public RegistrarProductoPage()
    {
        InitializeComponent();

        _productoService = new ProductoService();

        GuardarButton.Clicked += OnGuardarClicked;
        CancelarButton.Clicked += OnCancelarClicked;
    }

    // Registrar un nuevo producto
    private async void OnGuardarClicked(object? sender, EventArgs e)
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

        // Validar descripción
        if (string.IsNullOrWhiteSpace(DescripcionEditor.Text))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Ingresa la descripción del producto.",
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

        // Crear el producto
        var producto = new Producto
        {
            Nombre = NombreEntry.Text.Trim(),
            Descripcion = DescripcionEditor.Text.Trim(),
            Categoria = CategoriaPicker.SelectedItem.ToString()!,
            Precio = precio,
            ImagenUrl = ImagenUrlEntry.Text?.Trim() ?? "",
            ModoPreparacion = string.IsNullOrWhiteSpace(modoPreparacion)
                ? null
                : modoPreparacion,
            Activo = true
        };

        try
        {
            GuardarButton.IsEnabled = false;
            CancelarButton.IsEnabled = false;
            GuardarButton.Text = "Guardando...";

            bool registrado = await _productoService
                .RegistrarProductoAsync(producto);

            if (registrado)
            {
                await DisplayAlertAsync(
                    "Registro exitoso",
                    "El producto se registró correctamente.",
                    "Aceptar");

                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo registrar el producto.",
                    "Aceptar");
            }
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error de conexión",
                "No se pudo completar el registro. Consulta el catálogo antes de volver a intentarlo.",
                "Aceptar");
        }
        finally
        {
            GuardarButton.IsEnabled = true;
            CancelarButton.IsEnabled = true;
            GuardarButton.Text = "Guardar producto";
        }
    }

    // Cancelar el registro
    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
