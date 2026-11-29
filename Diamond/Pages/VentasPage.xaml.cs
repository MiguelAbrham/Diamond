
using Diamond.Models;
using Diamond.Services;
using System.Globalization;

namespace Diamond.Pages;

public partial class VentasPage : ContentPage
{
    private readonly VentaService _ventaService = new();
    private readonly PedidoService _pedidoService = new();

    private Pedido? _pedidoSeleccionado;

    private bool _cargandoPedidos;
    private bool _registrandoVenta;
    private bool _detallesCargados;
    private bool _consultandoHistorial;

    private int _versionSeleccion;

    public VentasPage()
    {
        InitializeComponent();

        BtnActualizar.Clicked += ActualizarPedidos_Clicked;
        ListaPedidos.SelectionChanged += PedidoSeleccionado_Changed;
        BtnDatosCliente.Clicked += DatosCliente_Clicked;

        SelectorMetodoPago.SelectedIndexChanged += MetodoPago_Changed;
        TxtMontoRecibido.TextChanged += MontoRecibido_Changed;

        BtnRegistrarVenta.Clicked += RegistrarVenta_Clicked;
        BtnHistorial.Clicked += Historial_Clicked;

        LimpiarSeleccion();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        MostrarEmpleadoActual();

        await CargarPedidosAsync();
    }

    // Mostrar al empleado que tiene la sesión iniciada
    private void MostrarEmpleadoActual()
    {
        string empleado =
            SesionService.SesionActiva
                ? TextoDisponible(
                    SesionService.UsuarioActual?.NombreCompleto)
                : "Sin sesión activa";

        LblEmpleadoActual.Text =
            $"Empleado en sesión: {empleado}";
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

    // Mostrar responsables del pedido seleccionado
    private void MostrarResponsablesPedido(Pedido pedido)
    {
        string responsableRegistro =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioRegistro,
                pedido.IdUsuarioRegistro);

        string responsablePreparacion =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioPreparacion,
                pedido.IdUsuarioPreparacion);

        LblResponsableRegistro.Text =
            $"Registrado por: {responsableRegistro}";

        LblResponsablePreparacion.Text =
            $"Preparado por: {responsablePreparacion}";
    }

    // Cargar pedidos pendientes de cobro
    private async Task CargarPedidosAsync()
    {
        if (_cargandoPedidos || _registrandoVenta)
            return;

        _cargandoPedidos = true;

        BtnActualizar.IsEnabled = false;
        ListaPedidos.IsEnabled = false;

        LimpiarSeleccion();

        try
        {
            var pedidos = await _ventaService
                .ObtenerPedidosPendientesAsync();

            ListaPedidos.ItemsSource = pedidos;

            LblCantidadPedidos.Text =
                $"Pedidos pendientes: {pedidos.Count}";
        }
        catch (Exception ex)
        {
            ListaPedidos.ItemsSource = null;

            LblCantidadPedidos.Text =
                "No se pudieron consultar los pedidos.";

            await DisplayAlertAsync(
                "Error",
                $"No se pudieron cargar los pedidos.\n{ex.Message}",
                "Aceptar");
        }
        finally
        {
            _cargandoPedidos = false;

            BtnActualizar.IsEnabled = true;
            ListaPedidos.IsEnabled = true;
        }
    }

    // Actualizar pedidos
    private async void ActualizarPedidos_Clicked(
        object? sender, EventArgs e)
    {
        await CargarPedidosAsync();
    }

    // Seleccionar un pedido
    private async void PedidoSeleccionado_Changed(
        object? sender, SelectionChangedEventArgs e)
    {
        if (_registrandoVenta || _cargandoPedidos)
            return;

        int versionActual = ++_versionSeleccion;

        _pedidoSeleccionado =
            e.CurrentSelection.FirstOrDefault() as Pedido;

        _detallesCargados = false;

        ListaDetalles.ItemsSource = null;

        SelectorMetodoPago.SelectedIndex = -1;
        TxtMontoRecibido.Text = string.Empty;

        LblCambio.Text = "$0.00";

        ActualizarControlesPago();

        if (_pedidoSeleccionado == null)
        {
            LimpiarSeleccion();
            return;
        }

        var pedido = _pedidoSeleccionado;

        LblPedidoSeleccionado.Text =
            $"Detalle del pedido #{pedido.IdPedido}";

        LblCliente.Text =
            $"Cliente: {TextoDisponible(pedido.NombreCliente)}";

        LblTotal.Text = $"${pedido.Total:N2}";

        // Mostrar al mesero y al cocinero responsables
        MostrarResponsablesPedido(pedido);

        BtnDatosCliente.IsEnabled = true;

        try
        {
            var detalles = await _pedidoService
                .ObtenerDetallesPedidoAsync(pedido.IdPedido);

            if (versionActual != _versionSeleccion)
                return;

            ListaDetalles.ItemsSource = detalles;

            _detallesCargados = detalles.Count > 0;

            ActualizarControlesPago();

            if (!_detallesCargados)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "El pedido no contiene productos.",
                    "Aceptar");
            }
        }
        catch (Exception ex)
        {
            if (versionActual != _versionSeleccion)
                return;

            await DisplayAlertAsync(
                "Error",
                $"No se pudieron cargar los detalles.\n{ex.Message}",
                "Aceptar");
        }
    }

    // Consultar datos del cliente
    private async void DatosCliente_Clicked(
        object? sender, EventArgs e)
    {
        if (_pedidoSeleccionado == null ||
            _registrandoVenta ||
            _cargandoPedidos)
        {
            return;
        }

        var pedido = _pedidoSeleccionado;

        string responsableRegistro =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioRegistro,
                pedido.IdUsuarioRegistro);

        string responsablePreparacion =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioPreparacion,
                pedido.IdUsuarioPreparacion);

        await DisplayAlertAsync(
            $"Datos del cliente - Pedido #{pedido.IdPedido}",
            $"Nombre:\n{TextoDisponible(pedido.NombreCliente)}\n\n" +
            $"Teléfono:\n{TextoDisponible(pedido.TelefonoCliente)}\n\n" +
            $"Correo electrónico:\n{TextoDisponible(pedido.CorreoCliente)}\n\n" +
            $"Registrado por:\n{responsableRegistro}\n\n" +
            $"Preparado por:\n{responsablePreparacion}",
            "Cerrar");
    }

    // Mostrar texto cuando no existe un dato
    private string TextoDisponible(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? "No registrado"
            : valor;
    }

    // Cambiar método de pago
    private void MetodoPago_Changed(
        object? sender, EventArgs e)
    {
        if (_pedidoSeleccionado == null)
        {
            ActualizarControlesPago();
            return;
        }

        string metodo =
            SelectorMetodoPago.SelectedItem?.ToString() ?? "";

        if (metodo == "Efectivo")
        {
            TxtMontoRecibido.Text = string.Empty;
        }
        else if (metodo == "Tarjeta" ||
                 metodo == "Transferencia")
        {
            TxtMontoRecibido.Text =
                _pedidoSeleccionado.Total.ToString(
                    "F2", CultureInfo.CurrentCulture);
        }
        else
        {
            TxtMontoRecibido.Text = string.Empty;
        }

        ActualizarControlesPago();
    }

    // Detectar cambios en el monto recibido
    private void MontoRecibido_Changed(
        object? sender, TextChangedEventArgs e)
    {
        ActualizarControlesPago();
    }

    // Obtener monto recibido
    private bool ObtenerMontoRecibido(out decimal monto)
    {
        return decimal.TryParse(
            TxtMontoRecibido.Text,
            NumberStyles.AllowDecimalPoint |
            NumberStyles.AllowLeadingWhite |
            NumberStyles.AllowTrailingWhite,
            CultureInfo.CurrentCulture,
            out monto)
            && monto >= 0
            && decimal.Round(monto, 2) == monto;
    }

    // Actualizar botones y calcular cambio
    private void ActualizarControlesPago()
    {
        bool disponible =
            _pedidoSeleccionado != null &&
            _detallesCargados &&
            !_registrandoVenta &&
            !_cargandoPedidos &&
            SesionService.SesionActiva;

        SelectorMetodoPago.IsEnabled = disponible;

        string metodo =
            SelectorMetodoPago.SelectedItem?.ToString() ?? "";

        TxtMontoRecibido.IsEnabled =
            disponible && metodo == "Efectivo";

        BtnRegistrarVenta.IsEnabled = false;

        LblCambio.Text = "$0.00";

        if (!disponible || _pedidoSeleccionado == null)
            return;

        if (metodo == "Efectivo")
        {
            if (ObtenerMontoRecibido(out decimal monto))
            {
                if (monto >= _pedidoSeleccionado.Total)
                {
                    decimal cambio =
                        monto - _pedidoSeleccionado.Total;

                    LblCambio.Text = $"${cambio:N2}";

                    BtnRegistrarVenta.IsEnabled = true;
                }
            }
        }
        else if (metodo == "Tarjeta" ||
                 metodo == "Transferencia")
        {
            BtnRegistrarVenta.IsEnabled = true;
        }
    }

    // Registrar una venta
    private async void RegistrarVenta_Clicked(
        object? sender, EventArgs e)
    {
        if (_registrandoVenta ||
            _cargandoPedidos ||
            _pedidoSeleccionado == null ||
            !_detallesCargados)
        {
            return;
        }

        if (!SesionService.SesionActiva)
        {
            await DisplayAlertAsync(
                "Sesión expirada",
                "Debes iniciar sesión nuevamente.",
                "Aceptar");

            SesionService.CerrarSesion();

            return;
        }

        var pedido = _pedidoSeleccionado;

        string metodo =
            SelectorMetodoPago.SelectedItem?.ToString() ?? "";

        if (metodo != "Efectivo" &&
            metodo != "Tarjeta" &&
            metodo != "Transferencia")
        {
            await DisplayAlertAsync(
                "Aviso",
                "Selecciona un método de pago.",
                "Aceptar");

            return;
        }

        decimal montoRecibido;

        if (metodo == "Efectivo")
        {
            if (!ObtenerMontoRecibido(out montoRecibido) ||
                montoRecibido < pedido.Total)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "El monto recibido es insuficiente o no es válido.",
                    "Aceptar");

                return;
            }
        }
        else
        {
            montoRecibido = pedido.Total;
        }

        decimal cambio = metodo == "Efectivo"
            ? montoRecibido - pedido.Total
            : 0;

        _registrandoVenta = true;

        HabilitarControles(false);

        bool actualizarPedidos = false;

        try
        {
            string responsableRegistro =
                ObtenerNombreResponsable(
                    pedido.NombreUsuarioRegistro,
                    pedido.IdUsuarioRegistro);

            string responsablePreparacion =
                ObtenerNombreResponsable(
                    pedido.NombreUsuarioPreparacion,
                    pedido.IdUsuarioPreparacion);

            string empleadoActual =
                TextoDisponible(
                    SesionService.UsuarioActual?.NombreCompleto);

            bool confirmar = await DisplayAlertAsync(
                "Confirmar venta",
                $"Pedido: #{pedido.IdPedido}\n" +
                $"Cliente: {TextoDisponible(pedido.NombreCliente)}\n\n" +
                $"Registrado por: {responsableRegistro}\n" +
                $"Preparado por: {responsablePreparacion}\n" +
                $"Empleado en sesión: {empleadoActual}\n\n" +
                $"Método de pago: {metodo}\n" +
                $"Total: ${pedido.Total:N2}\n" +
                $"Monto recibido: ${montoRecibido:N2}\n" +
                $"Cambio: ${cambio:N2}\n\n" +
                "¿Confirmas que recibiste el pago?",
                "Confirmar",
                "Cancelar");

            if (!confirmar)
                return;

            // El responsable de la venta se obtiene del token JWT
            // directamente en la API.

            var solicitud = new RegistrarVentaDto
            {
                IdPedido = pedido.IdPedido,
                MetodoPago = metodo,
                MontoRecibido = montoRecibido
            };

            var resultado = await _ventaService
                .RegistrarVentaAsync(solicitud);

            if (resultado.Exito && resultado.Venta != null)
            {
                actualizarPedidos = true;

                await MostrarVentaRegistradaAsync(
                    resultado.Venta,
                    pedido);
            }
            else
            {
                var ventaExistente =
                    await VerificarVentaRegistradaAsync(
                        pedido.IdPedido);

                if (ventaExistente != null)
                {
                    actualizarPedidos = true;

                    await MostrarVentaExistenteAsync(
                        ventaExistente,
                        pedido);
                }
                else
                {
                    actualizarPedidos = true;

                    await DisplayAlertAsync(
                        "Aviso",
                        resultado.Mensaje +
                        "\n\nVerifica el estado del pedido antes de reintentar.",
                        "Aceptar");
                }
            }
        }
        catch (Exception)
        {
            var ventaExistente =
                await VerificarVentaRegistradaAsync(
                    pedido.IdPedido);

            actualizarPedidos = true;

            if (ventaExistente != null)
            {
                await MostrarVentaExistenteAsync(
                    ventaExistente,
                    pedido);
            }
            else
            {
                await DisplayAlertAsync(
                    "Error de comunicación",
                    "No fue posible confirmar el registro de la venta.\n\n" +
                    "Consulta el historial y verifica el pago antes de volver a cobrar.",
                    "Aceptar");
            }
        }
        finally
        {
            _registrandoVenta = false;

            HabilitarControles(true);

            if (actualizarPedidos)
            {
                await CargarPedidosAsync();
            }
        }
    }

    // Obtener al responsable confirmado de una venta
    private string ObtenerResponsableVenta(Venta venta)
    {
        return ObtenerNombreResponsable(
            venta.NombreUsuarioVenta,
            venta.IdUsuarioVenta);
    }

    // Mostrar confirmación de venta
    private async Task MostrarVentaRegistradaAsync(
        Venta venta,
        Pedido pedido)
    {
        string responsableRegistro =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioRegistro,
                pedido.IdUsuarioRegistro);

        string responsablePreparacion =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioPreparacion,
                pedido.IdUsuarioPreparacion);

        string responsableVenta =
            ObtenerResponsableVenta(venta);

        await DisplayAlertAsync(
            "Venta realizada",
            $"Venta: #{venta.IdVenta}\n" +
            $"Pedido: #{venta.IdPedido}\n\n" +
            $"Registrado por: {responsableRegistro}\n" +
            $"Preparado por: {responsablePreparacion}\n" +
            $"Cobrado por: {responsableVenta}\n\n" +
            $"Método de pago: {venta.MetodoPago}\n" +
            $"Total: ${venta.Total:N2}\n" +
            $"Monto recibido: ${venta.MontoRecibido:N2}\n" +
            $"Cambio: ${venta.Cambio:N2}\n\n" +
            "La venta se registró correctamente.",
            "Aceptar");
    }

    // Informar que el pedido ya fue cobrado
    private async Task MostrarVentaExistenteAsync(
        Venta venta,
        Pedido pedido)
    {
        string responsableRegistro =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioRegistro,
                pedido.IdUsuarioRegistro);

        string responsablePreparacion =
            ObtenerNombreResponsable(
                pedido.NombreUsuarioPreparacion,
                pedido.IdUsuarioPreparacion);

        string responsableVenta =
            ObtenerResponsableVenta(venta);

        await DisplayAlertAsync(
            "Venta existente",
            $"El pedido #{venta.IdPedido} ya tiene una venta registrada.\n\n" +
            $"Venta: #{venta.IdVenta}\n\n" +
            $"Registrado por: {responsableRegistro}\n" +
            $"Preparado por: {responsablePreparacion}\n" +
            $"Cobrado por: {responsableVenta}\n\n" +
            $"Método de pago: {venta.MetodoPago}\n" +
            $"Total: ${venta.Total:N2}\n\n" +
            "Verifica estos datos. No vuelvas a cobrar el pedido.",
            "Aceptar");
    }

    // Verificar si una venta ya fue registrada
    private async Task<Venta?> VerificarVentaRegistradaAsync(
        int idPedido)
    {
        try
        {
            return await _ventaService
                .ObtenerVentaPorPedidoAsync(idPedido);
        }
        catch
        {
            return null;
        }
    }

    // Habilitar o bloquear controles
    private void HabilitarControles(bool habilitar)
    {
        ListaPedidos.IsEnabled = habilitar;
        BtnActualizar.IsEnabled = habilitar;

        BtnHistorial.IsEnabled =
            habilitar && !_consultandoHistorial;

        BtnDatosCliente.IsEnabled =
            habilitar && _pedidoSeleccionado != null;

        ActualizarControlesPago();
    }

    // Consultar historial de ventas
    private async void Historial_Clicked(
        object? sender, EventArgs e)
    {
        if (_registrandoVenta || _consultandoHistorial)
            return;

        _consultandoHistorial = true;

        BtnHistorial.IsEnabled = false;

        try
        {
            var ventas = await _ventaService
                .ObtenerVentasAsync();

            if (ventas.Count == 0)
            {
                await DisplayAlertAsync(
                    "Historial de ventas",
                    "Todavía no hay ventas registradas.",
                    "Aceptar");

                return;
            }

            decimal totalVentas = ventas.Sum(v => v.Total);

            var resumen = ventas
                .OrderByDescending(v => v.FechaVenta)
                .ThenByDescending(v => v.IdVenta)
                .Take(10)
                .Select(v =>
                    $"Venta #{v.IdVenta} - Pedido #{v.IdPedido}\n" +
                    $"Fecha: {v.FechaVenta.ToLocalTime():dd/MM/yyyy HH:mm}\n" +
                    $"Cobrado por: {ObtenerResponsableVenta(v)}\n" +
                    $"Método: {v.MetodoPago}\n" +
                    $"Total: ${v.Total:N2}");

            string mensaje =
                $"Ventas registradas: {ventas.Count}\n" +
                $"Importe total: ${totalVentas:N2}\n\n" +
                "Últimas 10 ventas:\n\n" +
                string.Join("\n\n", resumen);

            await DisplayAlertAsync(
                "Historial de ventas",
                mensaje,
                "Cerrar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"No se pudo consultar el historial.\n{ex.Message}",
                "Aceptar");
        }
        finally
        {
            _consultandoHistorial = false;

            BtnHistorial.IsEnabled = !_registrandoVenta;
        }
    }

    // Limpiar el pedido seleccionado
    private void LimpiarSeleccion()
    {
        _versionSeleccion++;

        _pedidoSeleccionado = null;
        _detallesCargados = false;

        ListaPedidos.SelectedItem = null;
        ListaDetalles.ItemsSource = null;

        LblPedidoSeleccionado.Text = "Selecciona un pedido";

        LblResponsableRegistro.Text = "Registrado por: --";

        LblResponsablePreparacion.Text = "Preparado por: --";

        LblCliente.Text = "Cliente: Sin seleccionar";
        LblTotal.Text = "$0.00";
        LblCambio.Text = "$0.00";

        SelectorMetodoPago.SelectedIndex = -1;
        TxtMontoRecibido.Text = string.Empty;

        BtnDatosCliente.IsEnabled = false;

        ActualizarControlesPago();
    }
}
