
using Diamond.Models;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;

namespace Diamond.Services;

public class ReporteService
{
    private readonly HttpClient _httpClient;

    public ReporteService()
    {
        _httpClient = ApiService.Cliente;
    }

    // Obtener el reporte general por rango de fechas
    public async Task<ReporteGeneral> ObtenerReporteGeneralAsync(
        DateTime fechaInicio,
        DateTime fechaFin)
    {
        fechaInicio = fechaInicio.Date;

        fechaFin = fechaFin.Date;

        // Validar las fechas
        if (fechaInicio > fechaFin)
        {
            throw new ArgumentException(
                "La fecha inicial no puede ser mayor que la fecha final.");
        }

        if (fechaInicio.Year < 2000)
        {
            throw new ArgumentException(
                "La fecha inicial no es válida.");
        }

        DateTime hoyLocal =
            DateTime.UtcNow.AddHours(-6).Date;

        if (fechaFin > hoyLocal)
        {
            throw new ArgumentException(
                "La fecha final no puede ser posterior al día actual.");
        }

        if ((fechaFin - fechaInicio).TotalDays > 365)
        {
            throw new ArgumentException(
                "El periodo máximo de consulta es de 366 días.");
        }

        // Convertir las fechas al formato requerido por la API
        string inicio = fechaInicio.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture);

        string fin = fechaFin.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture);

        // Construir la dirección de la petición
        string ruta =
            $"api/reportes/general?fechaInicio={inicio}&fechaFin={fin}";

        // Consultar la API utilizando el token de la sesión
        using var respuesta =
            await _httpClient.GetAsync(ruta);

        // Verificar si la sesión expiró
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "La sesión ha expirado. Inicia sesión nuevamente.");
        }

        // Verificar los permisos del empleado
        if (respuesta.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new InvalidOperationException(
                "No tienes permisos para consultar los reportes.");
        }

        // Verificar las validaciones de la API
        if (respuesta.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new ArgumentException(
                "El rango de fechas seleccionado no es válido.");
        }

        // Verificar otros errores del servidor
        if (!respuesta.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"No se pudo obtener el reporte. " +
                $"Código HTTP: {(int)respuesta.StatusCode}");
        }

        // Convertir la respuesta JSON al modelo
        var reporte = await respuesta.Content
            .ReadFromJsonAsync<ReporteGeneral>();

        if (reporte == null)
        {
            throw new InvalidOperationException(
                "El servidor no devolvió información del reporte.");
        }

        return reporte;
    }

    // Obtener el reporte del día actual
    public async Task<ReporteGeneral> ObtenerReporteHoyAsync()
    {
        DateTime hoy =
            DateTime.UtcNow.AddHours(-6).Date;

        return await ObtenerReporteGeneralAsync(
            hoy,
            hoy);
    }

    // Obtener el reporte del mes actual
    public async Task<ReporteGeneral> ObtenerReporteMesActualAsync()
    {
        DateTime hoy =
            DateTime.UtcNow.AddHours(-6).Date;

        DateTime inicioMes =
            new DateTime(hoy.Year, hoy.Month, 1);

        return await ObtenerReporteGeneralAsync(
            inicioMes,
            hoy);
    }

    // Obtener el reporte de los últimos siete días
    public async Task<ReporteGeneral> ObtenerReporteSemanaAsync()
    {
        DateTime hoy =
            DateTime.UtcNow.AddHours(-6).Date;

        return await ObtenerReporteGeneralAsync(
            hoy.AddDays(-6),
            hoy);
    }
}
