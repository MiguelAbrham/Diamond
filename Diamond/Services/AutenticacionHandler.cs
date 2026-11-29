using System.Net;
using System.Net.Http.Headers;

namespace Diamond.Services;

public class AutenticacionHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        bool esLogin =
            request.RequestUri?.AbsolutePath
                .TrimEnd('/')
                .Equals(
                    "/api/auth/login",
                    StringComparison.OrdinalIgnoreCase)
            == true;

        if (esLogin)
        {
            return await base.SendAsync(
                request,
                cancellationToken);
        }

        string? token = SesionService.ObtenerToken();

        if (string.IsNullOrWhiteSpace(token))
        {
            SesionService.CerrarSesion();

            return new HttpResponseMessage(
                HttpStatusCode.Unauthorized)
            {
                RequestMessage = request,
                Content = new StringContent(
                    "La sesión ha expirado.")
            };
        }

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token);

        var respuesta = await base.SendAsync(
            request,
            cancellationToken);

        if (respuesta.StatusCode ==
            HttpStatusCode.Unauthorized)
        {
            if (SesionService.UsuarioActual?.Token == token)
            {
                SesionService.CerrarSesion();
            }
        }

        return respuesta;
    }
}