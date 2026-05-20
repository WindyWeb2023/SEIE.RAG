using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Asistencia ──────────────────────────────────────────

public record AsistenciaDto(
    int IdClase,
    string Fecha,
    string Aula,
    int IdAlumno,
    string NombreAlumno,
    string[] Clases,
    decimal PorcentajeAsistencia
);

public record CrearAsistenciaDto(
    int IdDocente,
    string Fecha,
    string Aula,
    int IdAlumno,
    string Clase1, string Clase2, string Clase3, string Clase4, string Clase5,
    string Clase6, string Clase7, string Clase8, string Clase9, string Clase10,
    string Clase11, string Clase12, string Clase13, string Clase14, string Clase15
);

public record ActualizarAsistenciaDto(
    string Clase1, string Clase2, string Clase3, string Clase4, string Clase5,
    string Clase6, string Clase7, string Clase8, string Clase9, string Clase10,
    string Clase11, string Clase12, string Clase13, string Clase14, string Clase15
);

/// <summary>
/// Servicio para llamadas al endpoint de asistencia de SEIE.API.
/// </summary>
public class AsistenciaApiService
{
    private readonly HttpClient _http;

    public AsistenciaApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<AsistenciaDto>?> GetByCursoAsync(int cursoId)
        => await _http.GetFromJsonAsync<List<AsistenciaDto>>($"api/asistencia/curso/{cursoId}");

    public async Task<AsistenciaDto?> GetByAlumnoYCursoAsync(int alumnoId, int cursoId)
        => await _http.GetFromJsonAsync<AsistenciaDto>($"api/asistencia/alumno/{alumnoId}/curso/{cursoId}");

    public async Task<HttpResponseMessage> CrearAsync(CrearAsistenciaDto dto)
        => await _http.PostAsJsonAsync("api/asistencia", dto);

    public async Task<HttpResponseMessage> ActualizarAsync(int id, ActualizarAsistenciaDto dto)
        => await _http.PutAsJsonAsync($"api/asistencia/{id}", dto);
}
