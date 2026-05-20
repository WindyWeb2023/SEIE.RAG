using SEIE.API.DTOs.Reportes;

namespace SEIE.API.Services;

public interface IReportesService
{
    Task<IList<ReporteAlumnosDto>> GetAlumnosPorFilialAsync(int filialId);
    Task<IList<ReporteCalificacionesDto>> GetCalificacionesPorCursoAsync(int cursoId);
    Task<IList<ReporteAsistenciaDto>> GetAsistenciaPorCursoAsync(int cursoId);
    Task<IList<ReportePensionesDto>> GetPensionesPorAnioAsync(string anio);
    Task<ReporteVentasDto> GetVentasAsync(string? fechaInicio, string? fechaFin);
    Task<IList<ReporteDocentesDto>> GetDocentesAsync();
}
