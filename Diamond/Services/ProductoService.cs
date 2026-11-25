using Diamond.Models;
using System.Net.Http.Json;

namespace Diamond.Services;

public class ProductoService
{
    private readonly HttpClient _httpClient;

    public ProductoService()
    {
        _httpClient = new HttpClient();

        _httpClient.BaseAddress =
            new Uri("https://localhost:7032/");
    }

    // Consultar todos los productos activos
    public async Task<List<Producto>> ObtenerProductosAsync()
    {
        var productos = await _httpClient
            .GetFromJsonAsync<List<Producto>>("api/productos");

        return productos ?? new List<Producto>();
    }

    // Consultar un producto por su ID
    public async Task<Producto?> ObtenerProductoPorIdAsync(int id)
    {
        var respuesta = await _httpClient
            .GetAsync($"api/productos/{id}");

        if (!respuesta.IsSuccessStatusCode)
        {
            return null;
        }

        return await respuesta.Content
            .ReadFromJsonAsync<Producto>();
    }

    // Registrar un producto
    public async Task<bool> RegistrarProductoAsync(Producto producto)
    {
        var respuesta = await _httpClient
            .PostAsJsonAsync("api/productos", producto);

        return respuesta.IsSuccessStatusCode;
    }

    // Modificar un producto
    public async Task<bool> ModificarProductoAsync(Producto producto)
    {
        var respuesta = await _httpClient.PutAsJsonAsync(
            $"api/productos/{producto.IdProducto}", producto);

        return respuesta.IsSuccessStatusCode;
    }

    // Desactivar un producto
    public async Task<bool> DesactivarProductoAsync(int id)
    {
        var respuesta = await _httpClient
            .DeleteAsync($"api/productos/{id}");

        return respuesta.IsSuccessStatusCode;
    }
}