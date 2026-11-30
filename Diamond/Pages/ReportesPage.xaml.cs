
using Diamond.Models;
using Diamond.Services;
using System.Globalization;

namespace Diamond.Pages;

public partial class ReportesPage : ContentPage
{
    private readonly ReporteService _reporteService;

    private readonly ReportePdfService _reportePdfService;

    private ReporteGeneral? _reporteActual;

    private bool _cargandoReporte;

    private bool _reporteInicializado;

    private bool _exportandoPdf;

    private readonly CultureInfo _cultura =
        new CultureInfo("es-MX");

    public ReportesPage()
    {
        InitializeComponent();

        _reporteService = new ReporteService();

        _reportePdfService = new ReportePdfService();

        ConfigurarFechas();
    }

    // Verificar la sesión al abrir la página
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();
            return;
        }

        if (!SesionService.TieneRol("Administrador"))
        {
            await DisplayAlertAsync(
                "Acceso denegado",
                "No tienes permisos para consultar los reportes.",
                "Aceptar");

            await Shell.Current.GoToAsync("..");

            return;
        }

        LblEmpleadoActual.Text =
            $"Administrador: {SesionService.UsuarioActual?.NombreCompleto}";

        if (!_reporteInicializado)
        {
            _reporteInicializado = true;

            await CargarReporteAsync();
        }
    }

    // Obtener la fecha actual de la cafetería
    private static DateTime ObtenerFechaActual()
    {
        return DateTime.UtcNow.AddHours(-6).Date;
    }

    // Configurar las fechas iniciales
    private void ConfigurarFechas()
    {
        DateTime hoy = ObtenerFechaActual();

        FechaInicio.MinimumDate =
            new DateTime(2000, 1, 1);

        FechaFin.MinimumDate =
            new DateTime(2000, 1, 1);

        FechaInicio.MaximumDate = hoy;

        FechaFin.MaximumDate = hoy;

        FechaInicio.Date =
            new DateTime(hoy.Year, hoy.Month, 1);

        FechaFin.Date = hoy;
    }

    // Consultar el día actual
    private async void BtnHoy_Clicked(
        object sender,
        EventArgs e)
    {
        if (_cargandoReporte || _exportandoPdf)
            return;

        DateTime hoy = ObtenerFechaActual();

        FechaInicio.Date = hoy;

        FechaFin.Date = hoy;

        await CargarReporteAsync();
    }

    // Consultar los últimos siete días
    private async void BtnSemana_Clicked(
        object sender,
        EventArgs e)
    {
        if (_cargandoReporte || _exportandoPdf)
            return;

        DateTime hoy = ObtenerFechaActual();

        FechaInicio.Date = hoy.AddDays(-6);

        FechaFin.Date = hoy;

        await CargarReporteAsync();
    }

    // Consultar el mes actual
    private async void BtnMes_Clicked(
        object sender,
        EventArgs e)
    {
        if (_cargandoReporte || _exportandoPdf)
            return;

        DateTime hoy = ObtenerFechaActual();

        FechaInicio.Date =
            new DateTime(hoy.Year, hoy.Month, 1);

        FechaFin.Date = hoy;

        await CargarReporteAsync();
    }

    // Consultar un periodo personalizado
    private async void BtnConsultar_Clicked(
        object sender,
        EventArgs e)
    {
        await CargarReporteAsync();
    }

    // Consultar la información desde la API
    private async Task CargarReporteAsync()
    {
        if (_cargandoReporte || _exportandoPdf)
            return;

        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();

            return;
        }

        if (!SesionService.TieneRol("Administrador"))
        {
            await DisplayAlertAsync(
                "Acceso denegado",
                "No tienes permisos para consultar los reportes.",
                "Aceptar");

            return;
        }

        DateTime? inicioSeleccionado = FechaInicio.Date;

        DateTime? finSeleccionado = FechaFin.Date;

        if (!inicioSeleccionado.HasValue ||
            !finSeleccionado.HasValue)
        {
            await DisplayAlertAsync(
                "Validación",
                "Selecciona la fecha inicial y final.",
                "Aceptar");

            return;
        }

        DateTime inicio = inicioSeleccionado.Value.Date;

        DateTime fin = finSeleccionado.Value.Date;

        if (inicio > fin)
        {
            await DisplayAlertAsync(
                "Validación",
                "La fecha inicial no puede ser mayor que la fecha final.",
                "Aceptar");

            return;
        }

        if (fin > ObtenerFechaActual())
        {
            await DisplayAlertAsync(
                "Validación",
                "La fecha final no puede ser posterior al día actual.",
                "Aceptar");

            return;
        }

        if ((fin - inicio).TotalDays > 365)
        {
            await DisplayAlertAsync(
                "Validación",
                "El periodo máximo de consulta es de 366 días.",
                "Aceptar");

            return;
        }

        try
        {
            _cargandoReporte = true;

            _reporteActual = null;

            CambiarEstadoCarga(true);

            ContenidoReporte.IsVisible = false;

            LblEstado.Text =
                "Consultando información...";

            LblEstado.TextColor =
                Color.FromArgb("#754E36");

            var reporte = await _reporteService
                .ObtenerReporteGeneralAsync(
                    inicio,
                    fin);

            if (!SesionService.SesionActiva)
                return;

            MostrarReporte(reporte);

            _reporteActual = reporte;

            ContenidoReporte.IsVisible = true;

            MostrarPeriodoActual();
        }
        catch (Exception ex)
        {
            _reporteActual = null;

            ContenidoReporte.IsVisible = false;

            LblEstado.Text =
                "No se pudo cargar el reporte.";

            LblEstado.TextColor =
                Color.FromArgb("#C62828");

            if (SesionService.SesionActiva)
            {
                await DisplayAlertAsync(
                    "Error",
                    ex.Message,
                    "Aceptar");
            }
        }
        finally
        {
            _cargandoReporte = false;

            CambiarEstadoCarga(false);
        }
    }

    // Mostrar el periodo del reporte consultado
    private void MostrarPeriodoActual()
    {
        if (_reporteActual == null)
            return;

        LblEstado.Text =
            $"Periodo: {_reporteActual.FechaInicio:dd/MM/yyyy}" +
            $" al {_reporteActual.FechaFin:dd/MM/yyyy}";

        LblEstado.TextColor =
            Color.FromArgb("#426B4A");
    }

    // Mostrar la información del reporte
    private void MostrarReporte(
        ReporteGeneral reporte)
    {
        // Indicadores generales

        LblTotalIngresos.Text =
            reporte.TotalIngresos.ToString(
                "C2",
                _cultura);

        LblTotalVentas.Text =
            reporte.TotalVentas.ToString("N0");

        LblTotalPedidos.Text =
            reporte.TotalPedidos.ToString("N0");

        LblTotalProductos.Text =
            reporte.TotalProductosVendidos.ToString("N0");

        LblPromedioVenta.Text =
            reporte.PromedioPorVenta.ToString(
                "C2",
                _cultura);

        LblTotalStockBajo.Text =
            reporte.TotalInsumosStockBajo.ToString("N0");

        LblTotalStockBajo.TextColor =
            reporte.TotalInsumosStockBajo > 0
                ? Color.FromArgb("#C62828")
                : Color.FromArgb("#426B4A");

        // Gráficas

        SerieIngresos.ItemsSource =
            reporte.VentasPorDia;

        SerieMetodosPago.ItemsSource =
            reporte.VentasPorMetodo;

        SerieProductos.ItemsSource =
            reporte.ProductosMasVendidos;

        // Listas de información

        BindableLayout.SetItemsSource(
            ListaMetodosPago,
            reporte.VentasPorMetodo);

        BindableLayout.SetItemsSource(
            ListaProductos,
            reporte.ProductosMasVendidos);

        BindableLayout.SetItemsSource(
            ListaEmpleados,
            reporte.ActividadEmpleados);

        BindableLayout.SetItemsSource(
            ListaStockBajo,
            reporte.InsumosStockBajo);

        // Estado del inventario

        if (reporte.TotalInsumosStockBajo == 0)
        {
            LblEstadoInventario.Text =
                "No hay insumos con existencias bajas.";

            LblEstadoInventario.TextColor =
                Color.FromArgb("#426B4A");
        }
        else
        {
            LblEstadoInventario.Text =
                $"Hay {reporte.TotalInsumosStockBajo} " +
                "insumos que requieren atención.";

            LblEstadoInventario.TextColor =
                Color.FromArgb("#C62828");
        }
    }

    // Controlar los botones durante las operaciones
    private void CambiarEstadoCarga(bool cargando)
    {
        bool ocupado =
            cargando ||
            _cargandoReporte ||
            _exportandoPdf;

        IndicadorCarga.IsVisible = ocupado;

        IndicadorCarga.IsRunning = ocupado;

        BtnConsultar.IsEnabled = !ocupado;

        BtnHoy.IsEnabled = !ocupado;

        BtnSemana.IsEnabled = !ocupado;

        BtnMes.IsEnabled = !ocupado;

        FechaInicio.IsEnabled = !ocupado;

        FechaFin.IsEnabled = !ocupado;

        BtnExportarPdf.IsEnabled =
            !ocupado &&
            _reporteActual != null &&
            SesionService.SesionActiva &&
            SesionService.TieneRol("Administrador");
    }

    // Exportar el reporte a PDF
    private async void BtnExportarPdf_Clicked(
        object sender,
        EventArgs e)
    {
        if (_reporteActual == null ||
            _cargandoReporte ||
            _exportandoPdf)
        {
            return;
        }

        if (!SesionService.SesionActiva)
        {
            SesionService.CerrarSesion();

            return;
        }

        if (!SesionService.TieneRol("Administrador"))
        {
            await DisplayAlertAsync(
                "Acceso denegado",
                "No tienes permisos para exportar reportes.",
                "Aceptar");

            return;
        }

        // Comprobar que las fechas coincidan
        // con el último reporte consultado
        if (FechaInicio.Date !=
                _reporteActual.FechaInicio.Date ||
            FechaFin.Date !=
                _reporteActual.FechaFin.Date)
        {
            await DisplayAlertAsync(
                "Periodo modificado",
                "Primero consulta el reporte con las fechas seleccionadas.",
                "Aceptar");

            return;
        }

        try
        {
            _exportandoPdf = true;

            CambiarEstadoCarga(true);

            LblEstado.Text =
                "Generando documento PDF...";

            LblEstado.TextColor =
                Color.FromArgb("#754E36");

            // Descargar el documento desde la API
            string rutaArchivo =
                await _reportePdfService
                    .DescargarReporteAsync(
                        _reporteActual);

            if (!SesionService.SesionActiva)
                return;

            IndicadorCarga.IsRunning = false;

            IndicadorCarga.IsVisible = false;

            LblEstado.Text =
                "Documento PDF generado correctamente.";

            LblEstado.TextColor =
                Color.FromArgb("#426B4A");

            // Mostrar las opciones disponibles
            await MostrarOpcionesPdfAsync(
                rutaArchivo);
        }
        catch (OperationCanceledException)
        {
            LblEstado.Text =
                "La operación fue cancelada.";
        }
        catch (Exception ex)
        {
            LblEstado.Text =
                "No se pudo completar la exportación.";

            LblEstado.TextColor =
                Color.FromArgb("#C62828");

            if (SesionService.SesionActiva)
            {
                await DisplayAlertAsync(
                    "Error de exportación",
                    ex.Message,
                    "Aceptar");
            }
        }
        finally
        {
            _exportandoPdf = false;

            CambiarEstadoCarga(false);

            MostrarPeriodoActual();
        }
    }

    // Mostrar las opciones del documento PDF
    private async Task MostrarOpcionesPdfAsync(
        string rutaArchivo)
    {
        while (SesionService.SesionActiva &&
               SesionService.TieneRol("Administrador"))
        {
            string? opcion =
                await DisplayActionSheetAsync(
                    "Reporte PDF generado",
                    "Cerrar",
                    null,
                    "Abrir PDF",
                    "Guardar PDF",
                    "Compartir PDF");

            if (!SesionService.SesionActiva)
                return;

            if (string.IsNullOrWhiteSpace(opcion) ||
                opcion == "Cerrar")
            {
                return;
            }

            try
            {
                switch (opcion)
                {
                    case "Abrir PDF":

                        bool abierto =
                            await _reportePdfService
                                .AbrirReporteAsync(
                                    rutaArchivo);

                        if (!abierto)
                        {
                            await DisplayAlertAsync(
                                "Abrir PDF",
                                "No se encontró una aplicación disponible para abrir el documento.",
                                "Aceptar");
                        }
                        else
                        {
                            return;
                        }

                        break;

                    case "Guardar PDF":

                        bool guardado =
                            await _reportePdfService
                                .GuardarReporteAsync(
                                    rutaArchivo);

                        if (guardado)
                        {
                            await DisplayAlertAsync(
                                "Documento guardado",
                                "El reporte PDF se guardó correctamente.",
                                "Aceptar");
                        }

                        break;

                    case "Compartir PDF":

                        await _reportePdfService
                            .CompartirReporteAsync(
                                rutaArchivo);

                        return;

                    default:

                        return;
                }
            }
            catch (OperationCanceledException)
            {
                // El usuario canceló la operación
            }
            catch (Exception ex)
            {
                if (!SesionService.SesionActiva)
                    return;

                await DisplayAlertAsync(
                    "Error",
                    ex.Message,
                    "Aceptar");
            }
        }
    }
}
