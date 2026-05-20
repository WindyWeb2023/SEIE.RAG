using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Docentes ─────────────────────────────────────────────

public record DocenteDto(
    int IdDocente,
    string NombreDoc,
    string ApellidoDoc,
    string NombreFilial,
    string Ci,
    int Telefono,
    string NombreGrado,
    string Login
);

public record CrearDocenteDto(
    string NombreDoc,
    string ApellidoDoc,
    int IdFilial,
    string Ci,
    int Telefono,
    int IdGrado,
    int IdRol,
    string Login,
    string Password
);

public record ActualizarDocenteDto(
    string NombreDoc,
    string ApellidoDoc,
    int IdFilial,
    string Ci,
    int Telefono,
    int IdGrado,
    string Login
);

/// <summary>
/// Servicio para llamadas al endpoint de docentes de SEIE.API.
/// </summary>
public class DocentesApiService
{
    private readonly HttpClient _http;

    public DocentesApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<DocenteDto>?> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<DocenteDto>>("api/docentes");
    }

    public async Task<DocenteDto?> GetByIdAsync(int id)
    {
        var response = await _http.GetAsync($"api/docentes/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DocenteDto>();
    }

    /// <summary>Crea un docente. Retorna HttpResponseMessage para que el caller maneje 409, etc.</summary>
    public async Task<HttpResponseMessage> CrearAsync(CrearDocenteDto dto)
    {
        return await _http.PostAsJsonAsync("api/docentes", dto);
    }

    /// <summary>Actualiza un docente. Retorna HttpResponseMessage para que el caller maneje 409, etc.</summary>
    public async Task<HttpResponseMessage> ActualizarAsync(int id, ActualizarDocenteDto dto)
    {
        return await _http.PutAsJsonAsync($"api/docentes/{id}", dto);
    }
}
