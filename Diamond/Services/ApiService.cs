
namespace Diamond.Services;

public static class ApiService
{
    private static readonly HttpClient _httpClient =
        CrearHttpClient();

    public static HttpClient Cliente => _httpClient;

    private static HttpClient CrearHttpClient()
    {
        var handler = new AutenticacionHandler
        {
            InnerHandler = new HttpClientHandler()
        };

        var cliente = new HttpClient(handler)
        {
            // Direccion de Diamond.API en Render
            BaseAddress = new Uri(
                "https://diamond-api-jdqg.onrender.com/"),

            // Tiempo de espera para la API en la nube
            Timeout = TimeSpan.FromSeconds(120)
        };

        return cliente;
    }
}
