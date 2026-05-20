using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class CursoRepository : ICursoRepository
{
    private readonly DataContext _db;

    public CursoRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<List<Curso>> GetAllAsync()
        => await _db.Cursos
            .Include(c => c.Docente)
            .Include(c => c.Modulo)
            .Include(c => c.Libro)
            .Include(c => c.Horario)
            .Include(c => c.Inscripciones)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Curso?> GetByIdAsync(int id)
        => await _db.Cursos
            .Include(c => c.Docente)
            .Include(c => c.Modulo)
            .Include(c => c.Libro)
            .Include(c => c.Horario)
            .Include(c => c.Inscripciones)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdAula == id);

    public async Task<Curso> CreateAsync(Curso curso)
    {
        _db.Cursos.Add(curso);
        await _db.SaveChangesAsync();
        return curso;
    }

    public async Task<Curso> UpdateAsync(Curso curso)
    {
        _db.Cursos.Update(curso);
        await _db.SaveChangesAsync();
        return curso;
    }

    public async Task<int> ContarInscritosAsync(int idAula)
        => await _db.CurAlums.CountAsync(ca => ca.IdAula == idAula);
}
