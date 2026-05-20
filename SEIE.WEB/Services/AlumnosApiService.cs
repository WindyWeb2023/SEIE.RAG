using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Alumnos ──────────────────────────────────────────────

public record AlumnoDto(
    int IdAlumno,
    string NombreAlum,
    string ApellidoAlumn,
    int CiAlum,
    string NombreGrado,
    string NombreFilial,
    string NombreIdioma,
    string NombreBeca,
    int DescuentoBeca,
    string Curso,
    string FechaInscripcion
);

public record AlumnoPaginadoDto(
    List<AlumnoDto> Items,
    int TotalRegistros,
    int Pagina,
    int TamanoPagina
);

public class CrearAlumnoDto
{
    public string NombreAlum { get; set; } = string.Empty;
    public string ApellidoAlumn { get; set; } = string.Empty;
    public int CiAlum { get; set; }
    public int IdGrado { get; set; }
    public int Telefono { get; set; }
    public int IdFilial { get; set; }
    public int Matricula { get; set; }
    public string FechaInscripcion { get; set; } = string.Empty;
    public int? IdBeca { get; set; }
    public string Curso { get; set; } = string.Empty;
    public int IdIdioma { get; set; }
}

public class ActualizarAlumnoDto
{
    public string NombreAlum { get; set; } = string.Empty;
    public string ApellidoAlumn { get; set; } = string.Empty;
    public int CiAlum { get; set; }
    public int IdGrado { get; set; }
    public int Telefono { get; set; }
    public int IdFilial { get; set; }
    public int Matricula { get; set; }
    public string FechaInscripcion { get; set; } = string.Empty;
    public int? IdBeca { get; set; }
    public string Curso { get; set; } = string.Empty;
    public int IdIdioma { get; set; }
}

/// <summary>
/// Servicio para llamadas al endpoint de alumnos de SEIE.API.
/// </summary>
public class AlumnosApiService
{
    private readonly HttpClient _http;

    public AlumnosApiService(HttpClient http)
    {
        _http = http;
    }

    /// <summary>Obtiene alumnos paginados. El API acepta pagina y tamanoPagina.</summary>
    public async Task<AlumnoPaginadoDto?> GetPaginadoAsync(int pagina = 1, int tamano = 50)
    {
        return await _http.GetFromJsonAsync<AlumnoPaginadoDto>(
            $"api/alumnos?pagina={pagina}&tamanoPagina={tamano}");
    }

    /// <summary>Obtiene alumno por ID. Retorna null si no existe (404).</summary>
    public async Task<AlumnoDto?> GetByIdAsync(int id)
    {
        var response = await _http.GetAsync($"api/alumnos/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AlumnoDto>();
    }

    /// <summary>Obtiene alumno por CI. Retorna null si no existe (404).</summary>
    public async Task<AlumnoDto?> GetByCiAsync(int ci)
    {
        var response = await _http.GetAsync($"api/alumnos/ci/{ci}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AlumnoDto>();
    }

    /// <summary>Crea un alumno. Retorna HttpResponseMessage para que el caller maneje 409, etc.</summary>
    public async Task<HttpResponseMessage> CrearAsync(CrearAlumnoDto dto)
    {
        return await _http.PostAsJsonAsync("api/alumnos", dto);
    }

    /// <summary>Actualiza un alumno. Retorna HttpResponseMessage para que el caller maneje 409, etc.</summary>
    public async Task<HttpResponseMessage> ActualizarAsync(int id, ActualizarAlumnoDto dto)
    {
        return await _http.PutAsJsonAsync($"api/alumnos/{id}", dto);
    }

    /// <summary>Elimina un alumno. Retorna HttpResponseMessage para que el caller maneje 409, etc.</summary>
    public async Task<HttpResponseMessage> EliminarAsync(int id)
    {
        return await _http.DeleteAsync($"api/alumnos/{id}");
    }
}
