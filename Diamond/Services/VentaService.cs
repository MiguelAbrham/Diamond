using Diamond.Models;
using System.Net;
using System.Net.Http.Json;

namespace Diamond.Services;

public class VentaService
{
    private readonly HttpClient _httpClient;

    public VentaService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7032/");
    }

    // Consultar todas las ventas
    public async Task<List<Venta>> ObtenerVentasAsync()
    {
        var ventas = await _httpClient
            .GetFromJsonAsync<List<Venta>>("api/ventas");

        return ventas ?? new List<Venta>();
    }

    // Consultar pedidos pendientes de cobro
    public async Task<List<Pedido>> ObtenerPedidosPendientesAsync()
    {
        var pedidos = await _httpClient
            .GetFromJsonAsync<List<Pedido>>("api/ventas/pendientes");

        return pedidos ?? new List<Pedido>();
    }

    // Consultar una venta por su ID
    public async Task<Venta?> ObtenerVentaPorIdAsync(int id)
    {
        var respuesta = await _httpClient
            .GetAsync($"api/ventas/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content
            .ReadFromJsonAsync<Venta>();
    }

    // Consultar una venta por el ID del pedido
    public async Task<Venta?> ObtenerVentaPorPedidoAsync(int idPedido)
    {
        var respuesta = await _httpClient
            .GetAsync($"api/ventas/pedido/{idPedido}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content
            .ReadFromJsonAsync<Venta>();
    }

    // Registrar una nueva venta
    public async Task<(bool Exito, string Mensaje, Venta? Venta)>
        RegistrarVentaAsync(RegistrarVentaDto venta)
    {
        var respuesta = await _httpClient
            .PostAsJsonAsync("api/ventas", venta);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content
                .ReadAsStringAsync();

            return (false, error, null);
        }

        var ventaRegistrada = await respuesta.Content
            .ReadFromJsonAsync<Venta>();

        return (
            true,
            "Venta registrada correctamente.",
            ventaRegistrada
        );
    }
}