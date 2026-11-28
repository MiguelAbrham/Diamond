using Diamond.Models;
using System.Net.Http.Json;

namespace Diamond.Services;

public class PedidoService
{
    private readonly HttpClient _httpClient;

    public PedidoService()
    {
        _httpClient = new HttpClient();

        _httpClient.BaseAddress =
            new Uri("https://localhost:7032/");
    }

    // Consultar todos los pedidos
    public async Task<List<Pedido>> ObtenerPedidosAsync()
    {
        var pedidos = await _httpClient
            .GetFromJsonAsync<List<Pedido>>("api/pedidos");

        return pedidos ?? new List<Pedido>();
    }

    // Consultar un pedido por su ID
    public async Task<Pedido?> ObtenerPedidoPorIdAsync(int id)
    {
        var respuesta = await _httpClient
            .GetAsync($"api/pedidos/{id}");

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content
            .ReadFromJsonAsync<Pedido>();
    }

    // Consultar pedidos por estado
    public async Task<List<Pedido>> ObtenerPedidosPorEstadoAsync(
        string estado)
    {
        var pedidos = await _httpClient
            .GetFromJsonAsync<List<Pedido>>(
                $"api/pedidos/estado/{Uri.EscapeDataString(estado)}");

        return pedidos ?? new List<Pedido>();
    }

    // Consultar los detalles de un pedido
    public async Task<List<PedidoDetalle>> ObtenerDetallesPedidoAsync(
        int id)
    {
        var detalles = await _httpClient
            .GetFromJsonAsync<List<PedidoDetalle>>(
                $"api/pedidos/{id}/detalles");

        return detalles ?? new List<PedidoDetalle>();
    }

    // Registrar un nuevo pedido
    public async Task<(bool Exito, string Mensaje, Pedido? Pedido)>
        RegistrarPedidoAsync(RegistrarPedidoDto pedido)
    {
        var respuesta = await _httpClient
            .PostAsJsonAsync("api/pedidos", pedido);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content.ReadAsStringAsync();

            return (false, error, null);
        }

        var pedidoRegistrado = await respuesta.Content
            .ReadFromJsonAsync<Pedido>();

        return (
            true,
            "Pedido registrado correctamente.",
            pedidoRegistrado
        );
    }

    // Enviar un pedido a cocina
    public async Task<(bool Exito, string Mensaje)>
        EnviarPedidoACocinaAsync(int id)
    {
        var respuesta = await _httpClient
            .PutAsync($"api/pedidos/{id}/cocina", null);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content.ReadAsStringAsync();

            return (false, error);
        }

        return (true, "Pedido enviado a cocina correctamente.");
    }

    // Consultar las recetas de un pedido
    public async Task<RecetaPedidoDto?> ObtenerRecetasPedidoAsync(
        int id)
    {
        var respuesta = await _httpClient
            .GetAsync($"api/pedidos/{id}/recetas");

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content
            .ReadFromJsonAsync<RecetaPedidoDto>();
    }

    // Marcar un pedido como realizado
    public async Task<(bool Exito, string Mensaje)>
        RealizarPedidoAsync(int id)
    {
        var respuesta = await _httpClient
            .PutAsync($"api/pedidos/{id}/realizar", null);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content.ReadAsStringAsync();

            return (false, error);
        }

        return (true, "Pedido realizado correctamente.");
    }
}