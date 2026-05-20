using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Calificaciones ──────────────────────────────────────

public record PracticaDto(
    int IdPractica,
    int IdAlumno,
    string NombreAlumno,
    string Aula,
    decimal NotaPrac1,
    decimal NotaPrac2,
    decimal NotaPrac3,
    decimal NotaPrac4,
    decimal Promedio,
    decimal Ponderado
);

public record CrearPracticaDto(
    int IdAlumno,
    string Aula,
    decimal NotaPrac1,
    decimal NotaPrac2,
    decimal NotaPrac3,
    decimal NotaPrac4
);

public record ActualizarPracticaDto(
    decimal NotaPrac1,
    decimal NotaPrac2,
    decimal NotaPrac3,
    decimal NotaPrac4
);

public record ExamenDto(
    int IdExamen,
    int IdAlumno,
    string NombreAlumno,
    string Fecha,
    string Aula,
    decimal NotaLibro,
    decimal Ponderado,
    decimal PromGeneral,
    string Observacion
);

public record CrearExamenDto(
    int IdDocente,
    string Fecha,
    string Aula,
    int IdAlumno,
    decimal NotaLibro
);

public record ActualizarExamenDto(decimal NotaLibro);

public record PromGeneralDto(
    int IdPromGeneral,
    int IdAlumno,
    string NombreAlumno,
    decimal PromExa,
    decimal PromPrac,
    decimal PromGeneral,
    string Observacion
);

/// <summary>
/// Servicio para llamadas a los endpoints de calificaciones (prácticas, exámenes, promedio general) de SEIE.API.
/// </summary>
public class CalificacionesApiService
{
    private readonly HttpClient _http;

    public CalificacionesApiService(HttpClient http)
    {
        _http = http;
    }

    // ── Prácticas ──────────────────────────────────────────────────────────

    public async Task<PracticaDto?> GetPracticaAsync(int alumnoId, string aula)
    {
        return await _http.GetFromJsonAsync<PracticaDto>(
            $"api/practicas/alumno/{alumnoId}/curso/{aula}");
    }

    public async Task<PracticaDto?> CrearPracticaAsync(CrearPracticaDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/practicas", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PracticaDto>();
    }

    public async Task<PracticaDto?> ActualizarPracticaAsync(int id, ActualizarPracticaDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/practicas/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PracticaDto>();
    }

    // ── Exámenes ───────────────────────────────────────────────────────────

    public async Task<ExamenDto?> GetExamenAsync(int alumnoId, string aula)
    {
        return await _http.GetFromJsonAsync<ExamenDto>(
            $"api/examenes/alumno/{alumnoId}/curso/{aula}");
    }

    public async Task<ExamenDto?> CrearExamenAsync(CrearExamenDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/examenes", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ExamenDto>();
    }

    public async Task<ExamenDto?> ActualizarExamenAsync(int id, ActualizarExamenDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/examenes/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ExamenDto>();
    }

    // ── Promedio General ───────────────────────────────────────────────────

    public async Task<PromGeneralDto?> GetPromGeneralAsync(int alumnoId, string aula)
    {
        return await _http.GetFromJsonAsync<PromGeneralDto>(
            $"api/promgeneral/alumno/{alumnoId}/curso/{aula}");
    }

    public async Task<List<PromGeneralDto>?> GetPromGeneralCursoAsync(string aula)
    {
        return await _http.GetFromJsonAsync<List<PromGeneralDto>>(
            $"api/promgeneral/curso/{aula}");
    }
}
