using Diamond.Models;
using Diamond.Services;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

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

        MostrarEmpleadoActual();

        BtnRegistrarPedido.IsEnabled = false;
        BtnEnviarCocina.IsEnabled = false;
    }

    // Cargar los productos al abrir la pagina
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_idPedidoRegistrado.HasValue)
            MostrarEmpleadoActual();

        await CargarProductosAsync();
    }

    // Mostrar el empleado de la sesión antes de registrar
    private void MostrarEmpleadoActual()
    {
        var nombre = SesionService.UsuarioActual?.NombreCompleto;
        LblResponsablePedido.Text = SesionService.SesionActiva &&
            !string.IsNullOrWhiteSpace(nombre)
            ? $"Atendido por: {nombre}"
            : "Empleado: sin sesión activa";
    }

    // Mostrar únicamente el responsable confirmado por la API
    private void MostrarResponsableRegistrado(Pedido pedido)
    {
        string nombre = string.IsNullOrWhiteSpace(pedido.NombreUsuarioRegistro)
            ? (pedido.IdUsuarioRegistro.HasValue
                ? $"Empleado #{pedido.IdUsuarioRegistro.Value} (nombre no disponible)"
                : "Sin registro")
            : pedido.NombreUsuarioRegistro;

        LblResponsablePedido.Text = $"Registrado por: {nombre}";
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
        if (_registrandoPedido ||
            _idPedidoRegistrado.HasValue)
        {
            return;
        }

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
        if (_registrandoPedido ||
            _idPedidoRegistrado.HasValue)
        {
            return;
        }

        if (sender is Button boton &&
            boton.CommandParameter is PedidoDetalle detalle)
        {
            ActualizarCantidad(detalle, detalle.Cantidad + 1);
        }
    }

    // Disminuir la cantidad de un producto
    private void DisminuirCantidad_Clicked(object sender, EventArgs e)
    {
        if (_registrandoPedido ||
            _idPedidoRegistrado.HasValue)
        {
            return;
        }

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
        if (_registrandoPedido ||
            _idPedidoRegistrado.HasValue)
        {
            return;
        }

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

        BtnRegistrarPedido.IsEnabled =
            _pedidoActual.Count > 0 &&
            !_registrandoPedido &&
            !_idPedidoRegistrado.HasValue;
    }

    // Validar los datos del cliente
    private async Task<bool> ValidarDatosClienteAsync()
    {
        string nombre = TxtNombreCliente.Text?.Trim() ?? "";

        string telefono = TxtTelefonoCliente.Text?.Trim() ?? "";

        string correo = TxtCorreoCliente.Text?.Trim() ?? "";

        // Validar el nombre obligatorio
        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlertAsync(
                "Datos del cliente",
                "Ingrese el nombre del cliente.",
                "Aceptar");

            TxtNombreCliente.Focus();

            return false;
        }

        if (nombre.Length > 100)
        {
            await DisplayAlertAsync(
                "Datos del cliente",
                "El nombre no puede superar los 100 caracteres.",
                "Aceptar");

            return false;
        }

        // Validar la longitud del telefono
        if (telefono.Length > 20)
        {
            await DisplayAlertAsync(
                "Datos del cliente",
                "El teléfono no puede superar los 20 caracteres.",
                "Aceptar");

            TxtTelefonoCliente.Focus();

            return false;
        }

        // Validar el correo si se proporciona
        if (!string.IsNullOrWhiteSpace(correo))
        {
            if (correo.Length > 150 ||
                !new EmailAddressAttribute().IsValid(correo))
            {
                await DisplayAlertAsync(
                    "Correo electrónico",
                    "Ingrese un correo electrónico válido.",
                    "Aceptar");

                TxtCorreoCliente.Focus();

                return false;
            }
        }

        return true;
    }

    // Habilitar o bloquear los campos del pedido
    private void HabilitarCamposPedido(bool habilitar)
    {
        ListaProductos.IsEnabled = habilitar;

        ListaPedido.IsEnabled = habilitar;

        TxtNombreCliente.IsEnabled = habilitar;

        TxtTelefonoCliente.IsEnabled = habilitar;

        TxtCorreoCliente.IsEnabled = habilitar;

        TxtObservaciones.IsEnabled = habilitar;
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

        try
        {
            // Validar los datos antes de registrar
            if (!await ValidarDatosClienteAsync())
            {
                return;
            }

            HabilitarCamposPedido(false);

            // Preparar los datos del pedido
            var pedido = new RegistrarPedidoDto
            {
                NombreCliente =
                    TxtNombreCliente.Text?.Trim() ?? "",

                TelefonoCliente =
                    string.IsNullOrWhiteSpace(TxtTelefonoCliente.Text)
                        ? null
                        : TxtTelefonoCliente.Text.Trim(),

                CorreoCliente =
                    string.IsNullOrWhiteSpace(TxtCorreoCliente.Text)
                        ? null
                        : TxtCorreoCliente.Text.Trim(),

                Observaciones = TxtObservaciones.Text?.Trim(),

                Detalles = _pedidoActual
                    .Select(p => new RegistrarPedidoDetalleDto
                    {
                        IdProducto = p.IdProducto,
                        Cantidad = p.Cantidad
                    })
                    .ToList()
            };

            // Enviar el pedido a la API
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

            // Guardar el identificador del pedido registrado
            _idPedidoRegistrado = resultado.Pedido.IdPedido;

            MostrarResponsableRegistrado(resultado.Pedido);

            // Mostrar el total calculado por la API
            LblTotal.Text = $"${resultado.Pedido.Total:F2}";

            BtnRegistrarPedido.Text = "Pedido registrado";

            BtnEnviarCocina.IsEnabled = true;

            await DisplayAlertAsync(
                "Pedido registrado",
                $"Pedido #{_idPedidoRegistrado} guardado correctamente.\n\n" +
                $"Cliente: {pedido.NombreCliente}\n" +
                $"{LblResponsablePedido.Text}\n" +
                $"Total: ${resultado.Pedido.Total:F2}",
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

            HabilitarCamposPedido(puedeEditar);

            BtnRegistrarPedido.IsEnabled =
                puedeEditar && _pedidoActual.Count > 0;
        }
    }

    // Enviar el pedido registrado a cocina
    private async void EnviarCocina_Clicked(
        object sender, EventArgs e)
    {
        if (_enviandoCocina ||
            _registrandoPedido ||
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

        MostrarEmpleadoActual();

        _pedidoActual.Clear();

        // Limpiar los datos del cliente
        TxtNombreCliente.Text = "";

        TxtTelefonoCliente.Text = "";

        TxtCorreoCliente.Text = "";

        // Limpiar las observaciones
        TxtObservaciones.Text = "";

        // Restablecer el total
        LblTotal.Text = "$0.00";

        // Restablecer los botones
        BtnRegistrarPedido.Text = "Registrar pedido";

        BtnRegistrarPedido.IsEnabled = false;

        BtnEnviarCocina.IsEnabled = false;

        // Habilitar los campos para un nuevo pedido
        HabilitarCamposPedido(true);
    }
}
