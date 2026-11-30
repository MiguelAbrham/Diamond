
using Diamond.Models;
using CommunityToolkit.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;
using System.Globalization;
using System.Net;

namespace Diamond.Services;

public class ReportePdfService
{
    private readonly HttpClient _httpClient;

    public ReportePdfService()
    {
        _httpClient = ApiService.Cliente;
    }

    // Descargar el PDF generado por la API
    public async Task<string> DescargarReporteAsync(
        ReporteGeneral reporte)
    {
        if (!SesionService.SesionActiva)
        {
            throw new InvalidOperationException(
                "La sesión ha expirado.");
        }

        if (!SesionService.TieneRol("Administrador"))
        {
            throw new InvalidOperationException(
                "No tienes permisos para exportar reportes.");
        }

        string inicio = reporte.FechaInicio.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture);

        string fin = reporte.FechaFin.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture);

        string ruta =
            $"api/reportes/pdf?fechaInicio={inicio}&fechaFin={fin}";

        using var respuesta =
            await _httpClient.GetAsync(ruta);

        if (respuesta.StatusCode ==
            HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "La sesión ha expirado. Inicia sesión nuevamente.");
        }

        if (respuesta.StatusCode ==
            HttpStatusCode.Forbidden)
        {
            throw new InvalidOperationException(
                "No tienes permisos para exportar reportes.");
        }

        if (respuesta.StatusCode ==
            HttpStatusCode.BadRequest)
        {
            throw new ArgumentException(
                "El periodo seleccionado no es válido.");
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"No se pudo generar el PDF. " +
                $"Código HTTP: {(int)respuesta.StatusCode}");
        }

        // Verificar que la respuesta sea un PDF
        string? tipoContenido =
            respuesta.Content.Headers.ContentType?.MediaType;

        if (!string.Equals(
                tipoContenido,
                "application/pdf",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "El servidor no devolvió un documento PDF.");
        }

        byte[] contenido =
            await respuesta.Content.ReadAsByteArrayAsync();

        // Verificar la firma del archivo PDF
        if (contenido.Length < 5 ||
            contenido[0] != 37 ||
            contenido[1] != 80 ||
            contenido[2] != 68 ||
            contenido[3] != 70 ||
            contenido[4] != 45)
        {
            throw new InvalidOperationException(
                "El documento recibido no es un PDF válido.");
        }

        string nombreArchivo =
            $"Diamond_Reporte_{inicio}_{fin}.pdf";

        // Crear una carpeta temporal exclusiva
        string carpeta = Path.Combine(
            FileSystem.CacheDirectory,
            "ReportesDiamond",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(carpeta);

        string rutaArchivo = Path.Combine(
            carpeta,
            nombreArchivo);

        await File.WriteAllBytesAsync(
            rutaArchivo,
            contenido);

        return rutaArchivo;
    }

    // Guardar el PDF en una ubicación elegida por el usuario
    public async Task<bool> GuardarReporteAsync(
        string rutaArchivo)
    {
        VerificarArchivo(rutaArchivo);

        using var stream =
            File.OpenRead(rutaArchivo);

        var resultado = await FileSaver.Default.SaveAsync(
            Path.GetFileName(rutaArchivo),
            stream,
            CancellationToken.None);

        if (!resultado.IsSuccessful)
        {
            if (resultado.Exception is OperationCanceledException)
            {
                return false;
            }

            resultado.EnsureSuccess();
        }

        return resultado.IsSuccessful;
    }

    // Abrir el documento PDF
    public async Task<bool> AbrirReporteAsync(
        string rutaArchivo)
    {
        VerificarArchivo(rutaArchivo);

        return await Launcher.Default.OpenAsync(
            new OpenFileRequest
            {
                Title = "Reporte Diamond",

                File = new ReadOnlyFile(
                    rutaArchivo,
                    "application/pdf")
            });
    }

    // Compartir el documento PDF
    public async Task CompartirReporteAsync(
        string rutaArchivo)
    {
        VerificarArchivo(rutaArchivo);

        await Share.Default.RequestAsync(
            new ShareFileRequest
            {
                Title = "Compartir reporte Diamond",

                File = new ShareFile(
                    rutaArchivo,
                    "application/pdf")
            });
    }

    // Verificar sesión, permisos y existencia del archivo
    private static void VerificarArchivo(
        string rutaArchivo)
    {
        if (!SesionService.SesionActiva)
        {
            throw new InvalidOperationException(
                "La sesión ha expirado.");
        }

        if (!SesionService.TieneRol("Administrador"))
        {
            throw new InvalidOperationException(
                "No tienes permisos para utilizar este reporte.");
        }

        if (string.IsNullOrWhiteSpace(rutaArchivo) ||
            !File.Exists(rutaArchivo))
        {
            throw new FileNotFoundException(
                "No se encontró el documento PDF.");
        }
    }
}
