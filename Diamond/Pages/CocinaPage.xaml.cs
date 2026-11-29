
using Diamond.Models;
using Diamond.Services;
using System.Collections.ObjectModel;

namespace Diamond.Pages;

public partial class CocinaPage : ContentPage
{
    private readonly PedidoService _pedidoService;

    private readonly ObservableCollection<Pedido> _pedidos;

    private Pedido? _pedidoSeleccionado;

    private bool _cargandoPedidos = false;

    private bool _realizandoPedido = false;

    private bool _recetasCargadas = false;

    private int _versionSeleccion = 0;

    public CocinaPage()
    {
        InitializeComponent();

        _pedidoService = new PedidoService();

        _pedidos = new ObservableCollection<Pedido>();

        ListaPedidos.ItemsSource = _pedidos;

        BtnActualizar.Clicked += ActualizarPedidos_Clicked;

        ListaPedidos.SelectionChanged += PedidoSeleccionado_Changed;

        BtnRealizarPedido.Clicked += RealizarPedido_Clicked;

        BtnDatosCliente.Clicked += DatosCliente_Clicked;

        BtnDatosCliente.IsEnabled = false;

        BtnRealizarPedido.IsEnabled = false;
    }

    // Cargar los pedidos al entrar a la página
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Mostrar al empleado que tiene la sesión iniciada
        LblEmpleadoActual.Text =
            $"Empleado en sesión: " +
            $"{SesionService.UsuarioActual?.NombreCompleto ?? "Sin identificar"}";

        await CargarPedidosAsync();
    }

    // Obtener el nombre del responsable de una operación
    private static string ObtenerNombreResponsable(
        string? nombre,
        int? idUsuario)
    {
        if (!string.IsNullOrWhiteSpace(nombre))
        {
            return nombre;
        }

        if (idUsuario.HasValue && idUsuario.Value > 0)
        {
            return $"Empleado #{idUsuario.Value}";
        }

        return "Sin registro";
    }

    // Consultar los pedidos que están en cocina
    private async Task CargarPedidosAsync()
    {
        if (_cargandoPedidos || _realizandoPedido)
        {
            return;
        }

        _cargandoPedidos = true;

        BtnActualizar.IsEnabled = false;

        ListaPedidos.IsEnabled = false;

        BtnActualizar.Text = "Cargando pedidos...";

        LimpiarSeleccion();

        try
        {
            var pedidos = await _pedidoService
                .ObtenerPedidosPorEstadoAsync("En cocina");

            _pedidos.Clear();

            // Mostrar primero los pedidos más antiguos
            foreach (var pedido in pedidos
                .OrderBy(p => p.FechaPedido)
                .ThenBy(p => p.IdPedido))
            {
                _pedidos.Add(pedido);
            }

            LblCantidadPedidos.Text =
                $"Pedidos disponibles: {_pedidos.Count}";
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Error de conexión",
                "No fue posible conectar con el servidor. " +
                "Verifica que la API esté funcionando.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"No fue posible cargar los pedidos: {ex.Message}",
                "Aceptar");
        }
        finally
        {
            _cargandoPedidos = false;

            BtnActualizar.IsEnabled = true;

            ListaPedidos.IsEnabled = true;

            BtnActualizar.Text = "Actualizar pedidos";
        }
    }

    // Actualizar los pedidos manualmente
    private async void ActualizarPedidos_Clicked(
        object? sender, EventArgs e)
    {
        await CargarPedidosAsync();
    }

    // Detectar el pedido seleccionado
    private async void PedidoSeleccionado_Changed(
        object? sender, SelectionChangedEventArgs e)
    {
        if (_cargandoPedidos || _realizandoPedido)
        {
            return;
        }

        var pedido = e.CurrentSelection
            .FirstOrDefault() as Pedido;

        if (pedido == null)
        {
            LimpiarSeleccion();

            return;
        }

        _pedidoSeleccionado = pedido;

        BtnDatosCliente.IsEnabled = true;

        _recetasCargadas = false;

        int versionActual = ++_versionSeleccion;

        BtnRealizarPedido.IsEnabled = false;

        ListaRecetas.ItemsSource = null;

        LblPedidoSeleccionado.Text =
            $"Pedido #{pedido.IdPedido}";

        // Mostrar al empleado que registró el pedido
        string responsableRegistro =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioRegistro,
                pedido.IdUsuarioRegistro);

        LblResponsableRegistro.Text =
            $"Registrado por: {responsableRegistro}";

        LblCliente.Text =
            string.IsNullOrWhiteSpace(pedido.NombreCliente)
                ? "Cliente: Sin registrar"
                : $"Cliente: {pedido.NombreCliente}";

        LblObservaciones.Text =
            string.IsNullOrWhiteSpace(pedido.Observaciones)
                ? "Sin observaciones"
                : pedido.Observaciones;

        await CargarRecetasPedidoAsync(
            pedido.IdPedido,
            versionActual);
    }

    // Consultar los productos y recetas del pedido
    private async Task CargarRecetasPedidoAsync(
        int idPedido,
        int versionActual)
    {
        try
        {
            var receta = await _pedidoService
                .ObtenerRecetasPedidoAsync(idPedido);

            // Evitar mostrar información de otro pedido
            if (versionActual != _versionSeleccion ||
                _pedidoSeleccionado?.IdPedido != idPedido)
            {
                return;
            }

            if (receta == null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "No se encontró la información del pedido.",
                    "Aceptar");

                return;
            }

            // Verificar que el pedido continúe en cocina
            if (receta.Estado != "En cocina")
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "El estado del pedido ha cambiado. " +
                    "Se actualizará la lista de pedidos.",
                    "Aceptar");

                await CargarPedidosAsync();

                return;
            }

            ListaRecetas.ItemsSource = receta.Productos;

            LblObservaciones.Text =
                string.IsNullOrWhiteSpace(receta.Observaciones)
                    ? "Sin observaciones"
                    : receta.Observaciones;

            // Comprobar que existan productos y recetas
            _recetasCargadas =
                receta.Productos != null &&
                receta.Productos.Any() &&
                receta.Productos.All(p =>
                    p.Ingredientes != null &&
                    p.Ingredientes.Any());

            BtnRealizarPedido.IsEnabled =
                _recetasCargadas;

            if (!_recetasCargadas)
            {
                await DisplayAlertAsync(
                    "Receta incompleta",
                    "Uno o más productos no tienen ingredientes " +
                    "registrados en su receta.",
                    "Aceptar");
            }
        }
        catch (HttpRequestException)
        {
            if (versionActual != _versionSeleccion)
            {
                return;
            }

            await DisplayAlertAsync(
                "Error de conexión",
                "No fue posible consultar las recetas del pedido.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            if (versionActual != _versionSeleccion)
            {
                return;
            }

            await DisplayAlertAsync(
                "Error",
                $"No fue posible cargar las recetas: {ex.Message}",
                "Aceptar");
        }
    }

    // Consultar al responsable real de la preparación
    private async Task<string> ObtenerResponsablePreparacionAsync(
        int idPedido)
    {
        try
        {
            var pedido = await _pedidoService
                .ObtenerPedidoPorIdAsync(idPedido);

            if (pedido == null)
            {
                return "No se pudo consultar";
            }

            return ObtenerNombreResponsable(
                pedido.NombreUsuarioPreparacion,
                pedido.IdUsuarioPreparacion);
        }
        catch
        {
            return "No se pudo consultar";
        }
    }

    // Marcar un pedido como realizado
    private async void RealizarPedido_Clicked(
        object? sender, EventArgs e)
    {
        if (_realizandoPedido ||
            _cargandoPedidos ||
            !_recetasCargadas ||
            _pedidoSeleccionado == null)
        {
            return;
        }

        int idPedido = _pedidoSeleccionado.IdPedido;

        bool actualizarLista = false;

        _realizandoPedido = true;

        BtnRealizarPedido.IsEnabled = false;

        BtnActualizar.IsEnabled = false;

        ListaPedidos.IsEnabled = false;

        try
        {
            string empleado =
                SesionService.UsuarioActual?.NombreCompleto
                ?? "Sin identificar";

            bool confirmar = await DisplayAlertAsync(
                "Confirmar pedido",
                $"¿Confirmas que el pedido #{idPedido} " +
                "ha sido preparado completamente?\n\n" +
                $"Empleado en sesión: {empleado}\n\n" +
                "Se descontarán los insumos del inventario.",
                "Sí, realizar pedido",
                "Cancelar");

            if (!confirmar)
            {
                return;
            }

            BtnRealizarPedido.Text = "Procesando pedido...";

            actualizarLista = true;

            var resultado = await _pedidoService
                .RealizarPedidoAsync(idPedido);

            if (resultado.Exito)
            {
                // Consultar el responsable confirmado por la API
                string responsable =
                    await ObtenerResponsablePreparacionAsync(idPedido);

                await DisplayAlertAsync(
                    "Pedido realizado",
                    $"El pedido #{idPedido} se realizó correctamente.\n\n" +
                    $"Preparado por: {responsable}\n\n" +
                    "El inventario se actualizó automáticamente.",
                    "Aceptar");

                return;
            }

            // Comprobar si otro dispositivo realizó el pedido
            if (await VerificarPedidoRealizadoAsync(idPedido))
            {
                string responsable =
                    await ObtenerResponsablePreparacionAsync(idPedido);

                await DisplayAlertAsync(
                    "Pedido realizado",
                    $"El pedido #{idPedido} ya se encuentra realizado " +
                    "y su inventario fue descontado.\n\n" +
                    $"Preparado por: {responsable}",
                    "Aceptar");

                return;
            }

            // Mostrar el error devuelto por la API
            await DisplayAlertAsync(
                "No se pudo realizar el pedido",
                string.IsNullOrWhiteSpace(resultado.Mensaje)
                    ? "No fue posible completar el pedido."
                    : resultado.Mensaje,
                "Aceptar");
        }
        catch (Exception)
        {
            actualizarLista = true;

            // Verificar si el servidor guardó los cambios
            // antes de que se perdiera la conexión
            if (await VerificarPedidoRealizadoAsync(idPedido))
            {
                string responsable =
                    await ObtenerResponsablePreparacionAsync(idPedido);

                await DisplayAlertAsync(
                    "Pedido realizado",
                    $"Se confirmó que el pedido #{idPedido} " +
                    "fue realizado y su inventario actualizado.\n\n" +
                    $"Preparado por: {responsable}",
                    "Aceptar");
            }
            else
            {
                await DisplayAlertAsync(
                    "Resultado sin confirmar",
                    "No fue posible confirmar el resultado de la operación.\n\n" +
                    "Actualiza los pedidos y verifica su estado " +
                    "antes de intentarlo nuevamente.",
                    "Aceptar");
            }
        }
        finally
        {
            _realizandoPedido = false;

            BtnRealizarPedido.Text = "Pedido realizado";

            BtnActualizar.IsEnabled = true;

            ListaPedidos.IsEnabled = true;

            if (actualizarLista)
            {
                LimpiarSeleccion();

                await CargarPedidosAsync();
            }
            else
            {
                BtnRealizarPedido.IsEnabled =
                    _pedidoSeleccionado != null &&
                    _recetasCargadas;
            }
        }
    }

    // Verificar el estado real del pedido en la base de datos
    private async Task<bool> VerificarPedidoRealizadoAsync(
        int idPedido)
    {
        try
        {
            var pedido = await _pedidoService
                .ObtenerPedidoPorIdAsync(idPedido);

            return pedido != null &&
                   (pedido.Estado == "Realizado" ||
                    pedido.Estado == "Venta realizada") &&
                   pedido.InventarioDescontado;
        }
        catch
        {
            return false;
        }
    }

    // Limpiar la información del pedido seleccionado
    private void LimpiarSeleccion()
    {
        _versionSeleccion++;

        _pedidoSeleccionado = null;

        _recetasCargadas = false;

        ListaPedidos.SelectedItem = null;

        LblPedidoSeleccionado.Text = "Selecciona un pedido";

        LblResponsableRegistro.Text = "Registrado por: --";

        LblCliente.Text = "Cliente: --";

        LblObservaciones.Text = "Sin observaciones";

        ListaRecetas.ItemsSource = null;

        BtnRealizarPedido.IsEnabled = false;

        BtnDatosCliente.IsEnabled = false;
    }

    // Consultar los datos de contacto del cliente
    private async void DatosCliente_Clicked(
        object? sender, EventArgs e)
    {
        if (_pedidoSeleccionado == null ||
            _cargandoPedidos ||
            _realizandoPedido)
        {
            return;
        }

        var pedido = _pedidoSeleccionado;

        string nombre =
            string.IsNullOrWhiteSpace(pedido.NombreCliente)
                ? "No registrado"
                : pedido.NombreCliente;

        string telefono =
            string.IsNullOrWhiteSpace(pedido.TelefonoCliente)
                ? "No registrado"
                : pedido.TelefonoCliente;

        string correo =
            string.IsNullOrWhiteSpace(pedido.CorreoCliente)
                ? "No registrado"
                : pedido.CorreoCliente;

        string responsable =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioRegistro,
                pedido.IdUsuarioRegistro);

        await DisplayAlertAsync(
            $"Datos del cliente - Pedido #{pedido.IdPedido}",

            $"Nombre:\n{nombre}\n\n" +
            $"Teléfono:\n{telefono}\n\n" +
            $"Correo electrónico:\n{correo}\n\n" +
            $"Registrado por:\n{responsable}",

            "Cerrar");
    }
}
