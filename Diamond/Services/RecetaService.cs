using Diamond.Models;
using System.Net.Http.Json;

namespace Diamond.Services;

public class RecetaService
{
    private readonly HttpClient _httpClient;

    public RecetaService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7032/")
        };
    }

    // Consultar la receta de un producto
    public async Task<List<RecetaDetalle>>
        ObtenerRecetaPorProductoAsync(int idProducto)
    {
        var receta = await _httpClient
            .GetFromJsonAsync<List<RecetaDetalle>>(
                $"api/recetadetalles/producto/{idProducto}");

        return receta ?? new List<RecetaDetalle>();
    }

    // Consultar un detalle de receta por su ID
    public async Task<RecetaDetalle?>
        ObtenerRecetaDetalleAsync(int id)
    {
        return await _httpClient
            .GetFromJsonAsync<RecetaDetalle>(
                $"api/recetadetalles/{id}");
    }
    // Registrar un insumo en la receta de un producto
    public async Task<RecetaDetalle?> RegistrarRecetaDetalleAsync(
        int idProducto,
        int idInsumo,
        decimal cantidadNecesaria)
    {
        var solicitud = new
        {
            IdProducto = idProducto,
            IdInsumo = idInsumo,
            CantidadNecesaria = cantidadNecesaria
        };

        using var respuesta = await _httpClient.PostAsJsonAsync(
            "api/recetadetalles",
            solicitud);

        if (!respuesta.IsSuccessStatusCode)
        {
            var mensaje = await respuesta.Content.ReadAsStringAsync();

            throw new Exception(mensaje);
        }

        return await respuesta.Content
            .ReadFromJsonAsync<RecetaDetalle>();
    }
    // Modificar la cantidad de un insumo en la receta
    public async Task ModificarRecetaDetalleAsync(
        int idRecetaDetalle,
        decimal cantidadNecesaria)
    {
        var solicitud = new
        {
            CantidadNecesaria = cantidadNecesaria
        };

        using var respuesta = await _httpClient.PutAsJsonAsync(
            $"api/recetadetalles/{idRecetaDetalle}",
            solicitud);

        if (!respuesta.IsSuccessStatusCode)
        {
            var mensaje = await respuesta.Content.ReadAsStringAsync();

            throw new Exception(mensaje);
        }
    }
    // Eliminar un insumo de la receta de un producto
    public async Task EliminarRecetaDetalleAsync(
        int idRecetaDetalle)
    {
        using var respuesta = await _httpClient.DeleteAsync(
            $"api/recetadetalles/{idRecetaDetalle}");

        if (!respuesta.IsSuccessStatusCode)
        {
            var mensaje = await respuesta.Content.ReadAsStringAsync();

            throw new Exception(mensaje);
        }
    }
    }
