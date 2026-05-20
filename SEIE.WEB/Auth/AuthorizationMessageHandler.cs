using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using SEIE.WEB.Auth;

/// <summary>
/// DelegatingHandler que inyecta el Bearer token JWT en cada solicitud HTTP saliente.
/// Lee el token desde SeieAuthenticationStateProvider (memoria de sesión del servidor).
/// Detecta respuestas HTTP 401 (token expirado) y redirige al login.
/// </summary>
public class AuthorizationMessageHandler : DelegatingHandler
{
    private readonly SeieAuthenticationStateProvider _authStateProvider;
    private readonly NavigationManager _navigationManager;

    public AuthorizationMessageHandler(
        SeieAuthenticationStateProvider authStateProvider,
        NavigationManager navigationManager)
    {
        _authStateProvider = authStateProvider;
        _navigationManager = navigationManager;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = _authStateProvider.GetToken();

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        // Detectar token expirado (HTTP 401) y redirigir al login
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            _authStateProvider.CerrarSesion();
            try
            {
                _navigationManager.NavigateTo("/login?expired=true");
            }
            catch
            {
                // NavigationManager puede no estar disponible en ciertos contextos
            }

            // Para GET: devolver null JSON para que GetFromJsonAsync retorne null
            // en lugar de lanzar HttpRequestException (EnsureSuccessStatusCode)
            if (request.Method == HttpMethod.Get)
            {
                return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent("null", System.Text.Encoding.UTF8, "application/json")
                };
            }
        }

        return response;
    }
}
