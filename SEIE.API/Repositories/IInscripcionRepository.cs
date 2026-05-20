using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IInscripcionRepository
{
    Task<CurAlum> CreateAsync(CurAlum inscripcion);
    Task<List<CurAlum>> GetByAlumnoAsync(int alumnoId);
    Task<List<CurAlum>> GetByCursoAsync(int cursoId);
    Task<bool> ExisteInscripcionAsync(int alumnoId, int cursoId);
    Task<int> ContarInscritosAsync(int cursoId);
}
