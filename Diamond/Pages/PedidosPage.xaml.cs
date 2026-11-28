using Diamond.Models;
using Diamond.Services;
using System.Collections.ObjectModel;

namespace Diamond.Pages;

public partial class PedidosPage : ContentPage
{
    private readonly ProductoService _productoService = new();

    private readonly PedidoService _pedidoService = new();

    private List<Producto> _productos = new();

    private readonly ObservableCollection<PedidoDetalle> _pedidoActual
        = new();
    private int? _idPedidoRegistrado;

    private bool _registrandoPedido = false;
    private bool _enviandoCocina = false;

    public PedidosPage()
    {
        InitializeComponent();

        ListaPedido.ItemsSource = _pedidoActual;

        BtnRegistrarPedido.IsEnabled = false;
    }

    // Cargar los productos al abrir la pagina
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarProductosAsync();
    }

    // Consultar productos desde la API
    private async Task CargarProductosAsync()
    {
        try
        {
            _productos = await _productoService
                .ObtenerProductosAsync();

            ListaProductos.ItemsSource = _productos;

            CargarCategorias();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"No se pudieron cargar los productos: {ex.Message}",
                "Aceptar");
        }
    }

    // Cargar las categorias disponibles
    private void CargarCategorias()
    {
        var categorias = _productos
            .Select(p => p.Categoria)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        categorias.Insert(0, "Todas");

        SelectorCategoria.ItemsSource = categorias;

        SelectorCategoria.SelectedIndex = 0;
    }
    // Buscar productos por nombre
    private void BuscadorProductos_TextChanged(
        object sender, TextChangedEventArgs e)
    {
        FiltrarProductos();
    }

    // Detectar el cambio de categoria
    private void SelectorCategoria_SelectedIndexChanged(
        object sender, EventArgs e)
    {
        FiltrarProductos();
    }

    // Filtrar productos por nombre y categoria
    private void FiltrarProductos()
    {
        string texto = BuscadorProductos.Text?.Trim() ?? "";

        string categoria =
            SelectorCategoria.SelectedItem?.ToString() ?? "Todas";

        var productosFiltrados = _productos
            .Where(p =>
                (string.IsNullOrWhiteSpace(texto) ||
                 p.Nombre.Contains(
                     texto, StringComparison.OrdinalIgnoreCase))
                &&
                (categoria == "Todas" ||
                 p.Categoria == categoria))
            .ToList();

        ListaProductos.ItemsSource = productosFiltrados;
    }
    // Agregar un producto al pedido
    private void AgregarProducto_Clicked(object sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is Producto producto)
        {
            var detalleExistente = _pedidoActual
                .FirstOrDefault(p => p.IdProducto == producto.IdProducto);

            if (detalleExistente != null)
            {
                ActualizarCantidad(
                    detalleExistente, detalleExistente.Cantidad + 1);
            }
            else
            {
                var detalle = new PedidoDetalle
                {
                    IdProducto = producto.IdProducto,
                    NombreProducto = producto.Nombre,
                    Cantidad = 1,
                    PrecioUnitario = producto.Precio,
                    Subtotal = producto.Precio
                };

                _pedidoActual.Add(detalle);

                CalcularTotal();
            }
        }
    }

    // Aumentar la cantidad de un producto
    private void AumentarCantidad_Clicked(object sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is PedidoDetalle detalle)
        {
            ActualizarCantidad(detalle, detalle.Cantidad + 1);
        }
    }

    // Disminuir la cantidad de un producto
    private void DisminuirCantidad_Clicked(object sender, EventArgs e)
    {
        if (sender is Button boton &&
            boton.CommandParameter is PedidoDetalle detalle)
        {
            ActualizarCantidad(detalle, detalle.Cantidad - 1);
        }
    }

    // Actualizar la cantidad y el subtotal
    private void ActualizarCantidad(
        PedidoDetalle detalle, int nuevaCantidad)
    {
        int indice = _pedidoActual.IndexOf(detalle);

        if (indice < 0)
        {
            return;
        }

        if (nuevaCantidad <= 0)
        {
            _pedidoActual.RemoveAt(indice);
        }
        else
        {
            _pedidoActual[indice] = new PedidoDetalle
            {
                IdProducto = detalle.IdProducto,
                NombreProducto = detalle.NombreProducto,
                Cantidad = nuevaCantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                Subtotal = detalle.PrecioUnitario * nuevaCantidad
            };
        }

        CalcularTotal();
    }

    // Calcular el total del pedido
    private void CalcularTotal()
    {
        decimal total = _pedidoActual.Sum(p => p.Subtotal);

        LblTotal.Text = $"${total:F2}";

        BtnRegistrarPedido.IsEnabled = _pedidoActual.Count > 0;
    }
    // Registrar el pedido en la base de datos
    private async void RegistrarPedido_Clicked(
        object sender, EventArgs e)
    {
        if (_registrandoPedido ||
            _idPedidoRegistrado.HasValue ||
            _pedidoActual.Count == 0)
        {
            return;
        }

        _registrandoPedido = true;

        BtnRegistrarPedido.IsEnabled = false;
        ListaProductos.IsEnabled = false;
        ListaPedido.IsEnabled = false;
        TxtObservaciones.IsEnabled = false;

        try
        {
            var pedido = new RegistrarPedidoDto
            {
                Observaciones = TxtObservaciones.Text?.Trim(),

                Detalles = _pedidoActual
                    .Select(p => new RegistrarPedidoDetalleDto
                    {
                        IdProducto = p.IdProducto,
                        Cantidad = p.Cantidad
                    })
                    .ToList()
            };

            var resultado = await _pedidoService
                .RegistrarPedidoAsync(pedido);

            if (!resultado.Exito)
            {
                await DisplayAlertAsync(
                    "Error",
                    resultado.Mensaje,
                    "Aceptar");

                return;
            }

            if (resultado.Pedido == null ||
                resultado.Pedido.IdPedido <= 0)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "No se recibió el identificador del pedido. " +
                    "Verifique los pedidos registrados antes de reintentar.",
                    "Aceptar");

                return;
            }

            _idPedidoRegistrado = resultado.Pedido.IdPedido;

            LblTotal.Text = $"${resultado.Pedido.Total:F2}";

            BtnRegistrarPedido.Text = "Pedido registrado";

            BtnEnviarCocina.IsEnabled = true;

            await DisplayAlertAsync(
                "Pedido registrado",
                $"Pedido #{_idPedidoRegistrado} guardado correctamente.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error de comunicación",
                $"No se pudo confirmar el registro: {ex.Message}. " +
                "Verifique los pedidos registrados antes de reintentar.",
                "Aceptar");
        }
        finally
        {
            _registrandoPedido = false;

            bool puedeEditar = !_idPedidoRegistrado.HasValue;

            ListaProductos.IsEnabled = puedeEditar;
            ListaPedido.IsEnabled = puedeEditar;
            TxtObservaciones.IsEnabled = puedeEditar;

            BtnRegistrarPedido.IsEnabled =
                puedeEditar && _pedidoActual.Count > 0;
        }
    }
    // Enviar el pedido registrado a cocina
    private async void EnviarCocina_Clicked(
        object sender, EventArgs e)
    {
        if (_enviandoCocina ||
            !_idPedidoRegistrado.HasValue)
        {
            return;
        }

        _enviandoCocina = true;

        BtnEnviarCocina.IsEnabled = false;

        try
        {
            int idPedido = _idPedidoRegistrado.Value;

            var resultado = await _pedidoService
                .EnviarPedidoACocinaAsync(idPedido);

            if (!resultado.Exito)
            {
                // Verificar si el pedido ya fue enviado
                var pedido = await _pedidoService
                    .ObtenerPedidoPorIdAsync(idPedido);

                if (pedido?.Estado != "En cocina" &&
                    pedido?.Estado != "Realizado")
                {
                    await DisplayAlertAsync(
                        "Error",
                        resultado.Mensaje,
                        "Aceptar");

                    return;
                }
            }

            await DisplayAlertAsync(
                "Pedido enviado",
                $"El pedido #{idPedido} fue enviado a cocina.",
                "Aceptar");

            LimpiarPedido();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error de comunicación",
                $"No se pudo confirmar el envío: {ex.Message}",
                "Aceptar");
        }
        finally
        {
            _enviandoCocina = false;

            BtnEnviarCocina.IsEnabled =
                _idPedidoRegistrado.HasValue;
        }
    }
    // Preparar la pantalla para un nuevo pedido
    private void LimpiarPedido()
    {
        _idPedidoRegistrado = null;

        _pedidoActual.Clear();

        TxtObservaciones.Text = "";

        LblTotal.Text = "$0.00";

        BtnRegistrarPedido.Text = "Registrar pedido";

        BtnRegistrarPedido.IsEnabled = false;

        BtnEnviarCocina.IsEnabled = false;

        ListaProductos.IsEnabled = true;

        ListaPedido.IsEnabled = true;

        TxtObservaciones.IsEnabled = true;
    }
}