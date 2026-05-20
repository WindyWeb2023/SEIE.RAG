using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class PracticaRepository : IPracticaRepository
{
    private readonly DataContext _db;

    public PracticaRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<Practica> CreateAsync(Practica practica)
    {
        _db.Practicas.Add(practica);
        await _db.SaveChangesAsync();
        return practica;
    }

    public async Task<Practica?> GetByIdAsync(int id)
        => await _db.Practicas
            .Include(p => p.Alumno)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPractica == id);

    public async Task<Practica> UpdateAsync(Practica practica)
    {
        _db.Practicas.Update(practica);
        await _db.SaveChangesAsync();
        return practica;
    }

    /// <summary>
    /// Obtiene los registros de práctica de un alumno en un aula (id_aula del Curso como string).
    /// </summary>
    public async Task<List<Practica>> GetByAlumnoYAulaAsync(int alumnoId, string aula)
        => await _db.Practicas
            .Include(p => p.Alumno)
            .AsNoTracking()
            .Where(p => p.IdAlumno == alumnoId && p.Aula == aula)
            .ToListAsync();
}
