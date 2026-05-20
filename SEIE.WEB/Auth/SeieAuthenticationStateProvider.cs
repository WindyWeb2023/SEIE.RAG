using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using SEIE.WEB.Models;

namespace SEIE.WEB.Auth;

public class SeieAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly AuthenticationState _estadoAnonimo =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private readonly ProtectedSessionStorage _sessionStorage;
    private const string TokenKey = "seie_auth_token";

    private string? _token;
    private ClaimsPrincipal _usuario = new(new ClaimsIdentity());
    private bool _inicializado = false;

    public SeieAuthenticationStateProvider(ProtectedSessionStorage sessionStorage)
    {
        _sessionStorage = sessionStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        // Token ya en memoria — retornar inmediatamente
        if (!string.IsNullOrEmpty(_token))
            return new AuthenticationState(_usuario);

        // Solo intentar leer storage si aún no inicializamos
        if (!_inicializado)
        {
            try
            {
                var result = await _sessionStorage.GetAsync<string>(TokenKey);
                _inicializado = true;

                if (result.Success && !string.IsNullOrEmpty(result.Value))
                {
                    if (!EsTokenExpirado(result.Value))
                    {
                        _token = result.Value;
                        _usuario = ConstruirClaimsPrincipalDesdeToken(_token);
                        return new AuthenticationState(_usuario);
                    }
                    // Token expirado — limpiar storage
                    try { await _sessionStorage.DeleteAsync(TokenKey); } catch { }
                }
            }
            catch
            {
                // Pre-render: storage no disponible, retornar anónimo sin marcar como inicializado
                // para que se reintente cuando el circuito esté activo
            }
        }

        return _estadoAnonimo;
    }

    public string? GetToken() => _token;

    public async Task MarcarAutenticadoAsync(LoginResponseDto response)
    {
        _token = response.Token;
        _inicializado = true;
        _usuario = ConstruirClaimsPrincipal(response);

        try
        {
            await _sessionStorage.SetAsync(TokenKey, response.Token);
        }
        catch { }

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_usuario)));
    }

    public void MarcarAutenticado(LoginResponseDto response)
    {
        _token = response.Token;
        _inicializado = true;
        _usuario = ConstruirClaimsPrincipal(response);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_usuario)));
    }

    public async Task CerrarSesionAsync()
    {
        _token = null;
        _inicializado = true;
        _usuario = new ClaimsPrincipal(new ClaimsIdentity());

        try { await _sessionStorage.DeleteAsync(TokenKey); } catch { }

        NotifyAuthenticationStateChanged(Task.FromResult(_estadoAnonimo));
    }

    public void CerrarSesion()
    {
        _token = null;
        _usuario = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(_estadoAnonimo));
    }

    private static bool EsTokenExpirado(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return true;
            var payload = parts[1];
            int mod = payload.Length % 4;
            string padded = mod switch { 2 => payload + "==", 3 => payload + "=", _ => payload };
            var bytes = Convert.FromBase64String(padded.Replace('-', '+').Replace('_', '/'));
            var json = Encoding.UTF8.GetString(bytes);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("exp", out var exp))
            {
                var expTime = DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64());
                return expTime <= DateTimeOffset.UtcNow;
            }
            return true;
        }
        catch { return true; }
    }

    private static ClaimsPrincipal ConstruirClaimsPrincipalDesdeToken(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return new ClaimsPrincipal(new ClaimsIdentity());

            var payload = parts[1];
            int mod = payload.Length % 4;
            string padded = mod switch { 2 => payload + "==", 3 => payload + "=", _ => payload };

            var bytes = Convert.FromBase64String(padded.Replace('-', '+').Replace('_', '/'));
            var json = Encoding.UTF8.GetString(bytes);

            var claims = new List<Claim>();
            using var doc = JsonDocument.Parse(json);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                var value = prop.Value.ValueKind == JsonValueKind.String
                    ? prop.Value.GetString() ?? string.Empty
                    : prop.Value.ToString();
                claims.Add(new Claim(prop.Name, value));
            }

            return claims.Any()
                ? new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"))
                : new ClaimsPrincipal(new ClaimsIdentity());
        }
        catch
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }
    }

    private static ClaimsPrincipal ConstruirClaimsPrincipal(LoginResponseDto response)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, response.IdUsuario.ToString()),
            new(ClaimTypes.Name, response.NombreCompleto),
            new(ClaimTypes.Role, response.NombreRol),
            new("id_rol", response.IdRol.ToString()),
            new("id_filial", response.IdFilial.ToString()),
            new("nombre_rol", response.NombreRol),
            new("expiracion", response.Expiracion.ToString("O"))
        };

        try
        {
            var parts = response.Token.Split('.');
            if (parts.Length == 3)
            {
                var payload = parts[1];
                int mod = payload.Length % 4;
                string padded = mod switch { 2 => payload + "==", 3 => payload + "=", _ => payload };

                var bytes = Convert.FromBase64String(padded.Replace('-', '+').Replace('_', '/'));
                var json = Encoding.UTF8.GetString(bytes);

                using var doc = JsonDocument.Parse(json);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    var claimType = prop.Name;
                    var claimValue = prop.Value.ValueKind == JsonValueKind.String
                        ? prop.Value.GetString() ?? string.Empty
                        : prop.Value.ToString();

                    if (!claims.Any(c => c.Type == claimType))
                        claims.Add(new Claim(claimType, claimValue));
                }
            }
        }
        catch { }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
    }
}
