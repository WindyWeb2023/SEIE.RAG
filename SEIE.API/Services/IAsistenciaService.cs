using SEIE.API.DTOs.Asistencia;

namespace SEIE.API.Services;

public interface IAsistenciaService
{
    Task<AsistenciaDto> CreateAsync(CrearAsistenciaDto dto);
    Task<AsistenciaDto> UpdateAsync(int id, ActualizarAsistenciaDto dto);
    Task<AsistenciaDto> GetByAlumnoYCursoAsync(int alumnoId, int cursoId);
    Task<List<AsistenciaDto>> GetByCursoAsync(int cursoId);
}
