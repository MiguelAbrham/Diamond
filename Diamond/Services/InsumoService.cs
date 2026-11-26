using Diamond.Models;
using System.Net.Http.Json;

namespace Diamond.Services;

public class InsumoService
{
    private readonly HttpClient _httpClient;

    public InsumoService()
    {
        _httpClient = new HttpClient();

        _httpClient.BaseAddress =
            new Uri("https://localhost:7032/");
    }

    // Consultar todos los insumos activos
    public async Task<List<Insumo>> ObtenerInsumosAsync()
    {
        var insumos = await _httpClient
            .GetFromJsonAsync<List<Insumo>>("api/insumos");

        return insumos ?? new List<Insumo>();
    }

    // Consultar un insumo por su ID
    public async Task<Insumo?> ObtenerInsumoPorIdAsync(int id)
    {
        var respuesta = await _httpClient
            .GetAsync($"api/insumos/{id}");

        if (!respuesta.IsSuccessStatusCode)
        {
            return null;
        }

        return await respuesta.Content
            .ReadFromJsonAsync<Insumo>();
    }

    // Registrar un insumo
    public async Task<bool> RegistrarInsumoAsync(Insumo insumo)
    {
        var respuesta = await _httpClient
            .PostAsJsonAsync("api/insumos", insumo);

        return respuesta.IsSuccessStatusCode;
    }

    // Modificar un insumo
    public async Task<bool> ModificarInsumoAsync(Insumo insumo)
    {
        var respuesta = await _httpClient.PutAsJsonAsync(
            $"api/insumos/{insumo.IdInsumo}", insumo);

        return respuesta.IsSuccessStatusCode;
    }

    // Desactivar un insumo
    public async Task<bool> DesactivarInsumoAsync(int id)
    {
        var respuesta = await _httpClient
            .DeleteAsync($"api/insumos/{id}");

        return respuesta.IsSuccessStatusCode;
    }
    // Registrar entrada de un insumo
    public async Task<bool> RegistrarEntradaAsync(
        int id, decimal cantidad)
    {
        var respuesta = await _httpClient.PatchAsJsonAsync(
            $"api/insumos/{id}/entrada", cantidad);

        return respuesta.IsSuccessStatusCode;
    }
}