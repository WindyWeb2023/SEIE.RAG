using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class PromGeneralRepository : IPromGeneralRepository
{
    private readonly DataContext _db;

    public PromGeneralRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<PromGeneral> CreateAsync(PromGeneral promGeneral)
    {
        _db.PromediosGenerales.Add(promGeneral);
        await _db.SaveChangesAsync();
        return promGeneral;
    }

    public async Task<PromGeneral?> GetByAlumnoYExamenAsync(int alumnoId, int examenId)
        => await _db.PromediosGenerales
            .Include(pg => pg.Alumno)
            .FirstOrDefaultAsync(pg => pg.IdAlumno == alumnoId && pg.IdExamen == examenId);

    public async Task<PromGeneral?> GetByAlumnoYAulaAsync(int alumnoId, string aula)
        => await _db.PromediosGenerales
            .Include(pg => pg.Alumno)
            .Include(pg => pg.Examen)
            .Include(pg => pg.Practica)
            .AsNoTracking()
            .FirstOrDefaultAsync(pg =>
                pg.IdAlumno == alumnoId &&
                pg.Examen != null && pg.Examen.Aula == aula);

    public async Task<PromGeneral> UpdateAsync(PromGeneral promGeneral)
    {
        _db.PromediosGenerales.Update(promGeneral);
        await _db.SaveChangesAsync();
        return promGeneral;
    }

    /// <summary>
    /// Obtiene todos los promedios generales de un curso (aula), ordenados por prom_general desc.
    /// </summary>
    public async Task<List<PromGeneral>> GetByCursoAsync(string aula)
        => await _db.PromediosGenerales
            .Include(pg => pg.Alumno)
            .Include(pg => pg.Examen)
            .Include(pg => pg.Practica)
            .AsNoTracking()
            .Where(pg => pg.Examen != null && pg.Examen.Aula == aula)
            .OrderByDescending(pg => pg.PromGeneralVal)
            .ToListAsync();
}
