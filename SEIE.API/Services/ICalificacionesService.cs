using SEIE.API.DTOs.Calificaciones;

namespace SEIE.API.Services;

public interface ICalificacionesService
{
    // ── Prácticas ──────────────────────────────────────────────────────────
    Task<PracticaDto> CreatePracticaAsync(CrearPracticaDto dto);
    Task<PracticaDto> UpdatePracticaAsync(int id, ActualizarPracticaDto dto);
    Task<List<PracticaDto>> GetPracticasByAlumnoYCursoAsync(int alumnoId, int cursoId);

    // ── Exámenes ───────────────────────────────────────────────────────────
    Task<ExamenDto> CreateExamenAsync(CrearExamenDto dto);
    Task<ExamenDto> UpdateExamenAsync(int id, ActualizarExamenDto dto);
    Task<List<ExamenDto>> GetExamenesByAlumnoYCursoAsync(int alumnoId, int cursoId);

    // ── Promedio General ───────────────────────────────────────────────────
    Task<PromGeneralDto?> GetPromGeneralByAlumnoYCursoAsync(int alumnoId, int cursoId);
    Task<List<PromGeneralDto>> GetPromGeneralByCursoAsync(int cursoId);
}
