using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class AsistenciaRepository : IAsistenciaRepository
{
    private readonly DataContext _db;

    public AsistenciaRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<Asistencia> CreateAsync(Asistencia asistencia)
    {
        _db.Asistencias.Add(asistencia);
        await _db.SaveChangesAsync();
        return asistencia;
    }

    public async Task<Asistencia?> GetByIdAsync(int id)
        => await _db.Asistencias
            .Include(a => a.Alumno)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdClase == id);

    public async Task<Asistencia> UpdateAsync(Asistencia asistencia)
    {
        _db.Asistencias.Update(asistencia);
        await _db.SaveChangesAsync();
        return asistencia;
    }

    /// <summary>
    /// Obtiene el registro de asistencia de un alumno en un curso (por IdAula).
    /// La relación es: Asistencia.Aula == Curso.Aula donde Curso.IdAula == cursoId.
    /// </summary>
    public async Task<Asistencia?> GetByAlumnoYCursoAsync(int alumnoId, int cursoId)
    {
        var curso = await _db.Cursos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdAula == cursoId);

        if (curso is null) return null;

        return await _db.Asistencias
            .Include(a => a.Alumno)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == alumnoId && a.Aula == curso.Aula);
    }

    /// <summary>
    /// Obtiene todos los registros de asistencia de un curso (por IdAula).
    /// </summary>
    public async Task<List<Asistencia>> GetByCursoAsync(int cursoId)
    {
        var curso = await _db.Cursos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdAula == cursoId);

        if (curso is null) return [];

        return await _db.Asistencias
            .Include(a => a.Alumno)
            .AsNoTracking()
            .Where(a => a.Aula == curso.Aula)
            .ToListAsync();
    }
}
