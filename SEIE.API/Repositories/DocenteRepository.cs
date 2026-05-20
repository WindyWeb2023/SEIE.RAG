using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class DocenteRepository : IDocenteRepository
{
    private readonly DataContext _db;

    public DocenteRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<List<Docente>> GetAllAsync()
        => await _db.Docentes
            .Include(d => d.Filial)
            .Include(d => d.Grado)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Docente?> GetByIdAsync(int id)
        => await _db.Docentes
            .Include(d => d.Filial)
            .Include(d => d.Grado)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.IdDocente == id);

    public async Task<bool> ExisteCiAsync(string ci, int? excludeId = null)
        => await _db.Docentes.AnyAsync(d =>
            d.Ci == ci && (excludeId == null || d.IdDocente != excludeId));

    public async Task<bool> ExisteLoginAsync(string login, int? excludeId = null)
        => await _db.Docentes.AnyAsync(d =>
            d.Login == login && (excludeId == null || d.IdDocente != excludeId));

    public async Task<Docente> CreateAsync(Docente docente)
    {
        _db.Docentes.Add(docente);
        await _db.SaveChangesAsync();
        return docente;
    }

    public async Task<Docente> UpdateAsync(Docente docente)
    {
        _db.Docentes.Update(docente);
        await _db.SaveChangesAsync();
        return docente;
    }
}
