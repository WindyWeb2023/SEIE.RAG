using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class ExamenRepository : IExamenRepository
{
    private readonly DataContext _db;

    public ExamenRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<Examen> CreateAsync(Examen examen)
    {
        _db.Examenes.Add(examen);
        await _db.SaveChangesAsync();
        return examen;
    }

    public async Task<Examen?> GetByIdAsync(int id)
        => await _db.Examenes
            .Include(e => e.Alumno)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdExamen == id);

    public async Task<Examen> UpdateAsync(Examen examen)
    {
        _db.Examenes.Update(examen);
        await _db.SaveChangesAsync();
        return examen;
    }

    /// <summary>
    /// Obtiene los registros de examen de un alumno en un aula (id_aula del Curso como string).
    /// </summary>
    public async Task<List<Examen>> GetByAlumnoYAulaAsync(int alumnoId, string aula)
        => await _db.Examenes
            .Include(e => e.Alumno)
            .AsNoTracking()
            .Where(e => e.IdAlumno == alumnoId && e.Aula == aula)
            .ToListAsync();
}
