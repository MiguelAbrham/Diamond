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
            BaseAddress = new Uri("https://localhost:7032/"),

            Timeout = TimeSpan.FromSeconds(30)
        };

        return cliente;
    }
}