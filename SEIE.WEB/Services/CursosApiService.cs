using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Cursos ───────────────────────────────────────────────

public record CursoDto(
    int IdAula,
    string NombreCurso,
    string Aula,
    int IdDocente,
    string NombreDocente,
    string NombreModulo,
    string NombreLibro,
    string Turno,
    string Hora,
    string FechaIni,
    string FechaFin,
    int Capacidad,
    int AlumnosInscritos,
    int CuposDisponibles
);

public record CrearCursoDto(
    int IdDocente,
    string IdModulo,
    int IdLibro,
    int IdHorario,
    string NombreCurso,
    string Aula,
    string FechaIni,
    string FechaFin,
    int Capacidad
);

public record ActualizarCursoDto(
    int IdDocente,
    string IdModulo,
    int IdLibro,
    int IdHorario,
    string NombreCurso,
    string Aula,
    string FechaIni,
    string FechaFin,
    int Capacidad
);

/// <summary>
/// Servicio para llamadas al endpoint de cursos de SEIE.API.
/// </summary>
public class CursosApiService
{
    private readonly HttpClient _http;

    public CursosApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<CursoDto>?> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<CursoDto>>("api/cursos");
    }

    public async Task<CursoDto?> GetByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<CursoDto>($"api/cursos/{id}");
    }

    public async Task<HttpResponseMessage> CrearAsync(CrearCursoDto dto)
        => await _http.PostAsJsonAsync("api/cursos", dto);

    public async Task<HttpResponseMessage> ActualizarAsync(int id, ActualizarCursoDto dto)
        => await _http.PutAsJsonAsync($"api/cursos/{id}", dto);
}
