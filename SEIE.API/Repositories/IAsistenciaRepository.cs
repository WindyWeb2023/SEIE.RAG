using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IAsistenciaRepository
{
    Task<Asistencia> CreateAsync(Asistencia asistencia);
    Task<Asistencia?> GetByIdAsync(int id);
    Task<Asistencia> UpdateAsync(Asistencia asistencia);
    Task<Asistencia?> GetByAlumnoYCursoAsync(int alumnoId, int cursoId);
    Task<List<Asistencia>> GetByCursoAsync(int cursoId);
}
