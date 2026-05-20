using System.Net.Http.Json;
using SEIE.WEB.Models;

namespace SEIE.WEB.Services;

/// <summary>
/// Servicio para llamadas al endpoint de autenticación de SEIE.API.
/// </summary>
public class AuthApiService
{
    private readonly HttpClient _http;

    public AuthApiService(HttpClient http)
    {
        _http = http;
    }

    /// <summary>
    /// Envía las credenciales al API y retorna el LoginResponseDto con el token JWT.
    /// Retorna null si las credenciales son inválidas (HTTP 401).
    /// </summary>
    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
            response.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<LoginResponseDto>();
    }
}
