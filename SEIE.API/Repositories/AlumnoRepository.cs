using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class AlumnoRepository : IAlumnoRepository
{
    private readonly DataContext _db;

    public AlumnoRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<(List<Alumno> Items, int Total)> GetPaginadoAsync(int pagina, int tamanoPagina)
    {
        var query = _db.Alumnos
            .Include(a => a.Grado)
            .Include(a => a.Filial)
            .Include(a => a.Idioma)
            .Include(a => a.Beca)
            .AsNoTracking();

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(a => a.IdAlumno)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Alumno?> GetByIdAsync(int id)
        => await _db.Alumnos
            .Include(a => a.Grado)
            .Include(a => a.Filial)
            .Include(a => a.Idioma)
            .Include(a => a.Beca)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == id);

    public async Task<Alumno?> GetByCiAsync(int ci)
        => await _db.Alumnos
            .Include(a => a.Grado)
            .Include(a => a.Filial)
            .Include(a => a.Idioma)
            .Include(a => a.Beca)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CiAlum == ci);

    public async Task<Alumno> CreateAsync(Alumno alumno)
    {
        _db.Alumnos.Add(alumno);
        await _db.SaveChangesAsync();
        return alumno;
    }

    public async Task<Alumno> UpdateAsync(Alumno alumno)
    {
        _db.Alumnos.Update(alumno);
        await _db.SaveChangesAsync();
        return alumno;
    }

    public async Task DeleteAsync(int id)
    {
        var alumno = await _db.Alumnos.FindAsync(id);
        if (alumno is not null)
        {
            _db.Alumnos.Remove(alumno);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<bool> ExisteCiAsync(int ci, int? excludeId = null)
        => await _db.Alumnos.AnyAsync(a =>
            a.CiAlum == ci && (excludeId == null || a.IdAlumno != excludeId));

    public async Task<bool> TieneInscripcionesActivasAsync(int alumnoId)
        => await _db.CurAlums.AnyAsync(c => c.IdAlumno == alumnoId);
}
