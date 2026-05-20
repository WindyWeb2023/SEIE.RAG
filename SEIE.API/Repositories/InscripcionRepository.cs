using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class InscripcionRepository : IInscripcionRepository
{
    private readonly DataContext _db;

    public InscripcionRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<CurAlum> CreateAsync(CurAlum inscripcion)
    {
        _db.CurAlums.Add(inscripcion);
        await _db.SaveChangesAsync();
        return inscripcion;
    }

    public async Task<List<CurAlum>> GetByAlumnoAsync(int alumnoId)
        => await _db.CurAlums
            .Include(c => c.Alumno)
            .Include(c => c.Curso)
                .ThenInclude(cu => cu!.Docente)
            .Include(c => c.Curso)
                .ThenInclude(cu => cu!.Modulo)
            .Include(c => c.Curso)
                .ThenInclude(cu => cu!.Libro)
            .Include(c => c.Curso)
                .ThenInclude(cu => cu!.Horario)
            .AsNoTracking()
            .Where(c => c.IdAlumno == alumnoId)
            .ToListAsync();

    public async Task<List<CurAlum>> GetByCursoAsync(int cursoId)
        => await _db.CurAlums
            .Include(c => c.Alumno)
                .ThenInclude(a => a!.Filial)
            .AsNoTracking()
            .Where(c => c.IdAula == cursoId)
            .ToListAsync();

    public async Task<bool> ExisteInscripcionAsync(int alumnoId, int cursoId)
        => await _db.CurAlums.AnyAsync(c => c.IdAlumno == alumnoId && c.IdAula == cursoId);

    public async Task<int> ContarInscritosAsync(int cursoId)
        => await _db.CurAlums.CountAsync(c => c.IdAula == cursoId);
}
