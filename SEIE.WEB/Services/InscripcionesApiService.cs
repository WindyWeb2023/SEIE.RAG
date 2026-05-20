using System.Net.Http.Json;

namespace SEIE.WEB.Services;

public record InscripcionDto(
    int IdCurAlum,
    int IdAlumno,
    string NombreAlumno,
    int IdAula,
    string NombreCurso,
    string NombreDocente,
    string NombreModulo,
    string NombreLibro,
    string Turno,
    string Hora
);

public record CrearInscripcionDto(int IdAlumno, int IdAula);

public class InscripcionesApiService
{
    private readonly HttpClient _http;
    public InscripcionesApiService(HttpClient http) => _http = http;

    public async Task<HttpResponseMessage> InscribirAsync(CrearInscripcionDto dto)
        => await _http.PostAsJsonAsync("api/inscripciones", dto);

    public async Task<List<InscripcionDto>?> GetByAlumnoAsync(int alumnoId)
        => await _http.GetFromJsonAsync<List<InscripcionDto>>($"api/inscripciones/alumno/{alumnoId}");

    public async Task<List<InscripcionDto>?> GetByCursoAsync(int cursoId)
        => await _http.GetFromJsonAsync<List<InscripcionDto>>($"api/inscripciones/curso/{cursoId}");
}
