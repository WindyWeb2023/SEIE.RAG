using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Reportes ─────────────────────────────────────────────

public record ReporteAlumnoFilialDto(
    int IdAlumno,
    string NombreCompleto,
    int CiAlum,
    string NombreIdioma,
    string NombreBeca,
    string Curso
);

public record ReporteCalificacionesCursoDto(
    int IdAlumno,
    string NombreAlumno,
    decimal NotaPrac1,
    decimal NotaPrac2,
    decimal NotaPrac3,
    decimal NotaPrac4,
    decimal PromedioPrac,
    decimal PonderadoPrac,
    decimal NotaExamen,
    decimal PonderadoExamen,
    decimal PromGeneral,
    string Observacion
);

public record ReporteAsistenciaCursoDto(
    int IdAlumno,
    string NombreAlumno,
    string[] Clases,
    decimal PorcentajeAsistencia
);

public record ReportePensionAnioDto(
    int IdAlumno,
    string NombreAlumno,
    string Febrero,
    string Marzo,
    string Abril,
    string Mayo,
    string Junio,
    string Julio,
    string Agosto,
    string Septiembre,
    string Octubre,
    string Noviembre,
    int Monto,
    int TotalPagado
);

public record ReporteDocenteDto(
    int IdDocente,
    string NombreCompleto,
    string Ci,
    string NombreFilial,
    string NombreGrado,
    List<string> Cursos
);

/// <summary>
/// Servicio para llamadas al endpoint de reportes de SEIE.API.
/// </summary>
public class ReportesApiService
{
    private readonly HttpClient _http;

    public ReportesApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ReporteAlumnoFilialDto>?> GetAlumnosPorFilialAsync(int filialId)
    {
        return await _http.GetFromJsonAsync<List<ReporteAlumnoFilialDto>>(
            $"api/reportes/alumnos/filial/{filialId}");
    }

    public async Task<List<ReporteCalificacionesCursoDto>?> GetCalificacionesPorCursoAsync(int cursoId)
    {
        return await _http.GetFromJsonAsync<List<ReporteCalificacionesCursoDto>>(
            $"api/reportes/calificaciones/curso/{cursoId}");
    }

    public async Task<List<ReporteAsistenciaCursoDto>?> GetAsistenciaPorCursoAsync(int cursoId)
    {
        return await _http.GetFromJsonAsync<List<ReporteAsistenciaCursoDto>>(
            $"api/reportes/asistencia/curso/{cursoId}");
    }

    public async Task<List<ReportePensionAnioDto>?> GetPensionesPorAnioAsync(string anio)
    {
        return await _http.GetFromJsonAsync<List<ReportePensionAnioDto>>(
            $"api/reportes/pensiones/anio/{anio}");
    }

    public async Task<ReporteVentasDto?> GetVentasAsync(string fechaInicio, string fechaFin)
    {
        return await _http.GetFromJsonAsync<ReporteVentasDto>(
            $"api/reportes/ventas?fechaInicio={fechaInicio}&fechaFin={fechaFin}");
    }

    public async Task<List<ReporteDocenteDto>?> GetDocentesAsync()
    {
        return await _http.GetFromJsonAsync<List<ReporteDocenteDto>>("api/reportes/docentes");
    }
}
