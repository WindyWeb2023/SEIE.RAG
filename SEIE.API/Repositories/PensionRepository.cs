using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class PensionRepository : IPensionRepository
{
    private readonly DataContext _db;

    public PensionRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<Pension> CreateAsync(Pension pension)
    {
        _db.Pensiones.Add(pension);
        await _db.SaveChangesAsync();
        return pension;
    }

    public async Task<Pension?> GetByAlumnoAnioAsync(int alumnoId, string anio)
        => await _db.Pensiones
            .Include(p => p.Alumno)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdAlumno == alumnoId && p.Anio == anio);

    public async Task<Pension?> GetByIdAsync(int id)
        => await _db.Pensiones
            .Include(p => p.Alumno)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPension == id);

    public async Task<Pension> UpdateMesesAsync(Pension pension)
    {
        _db.Pensiones.Update(pension);
        await _db.SaveChangesAsync();
        return pension;
    }

    public async Task<bool> ExistePensionAsync(int alumnoId, string anio)
        => await _db.Pensiones.AnyAsync(p => p.IdAlumno == alumnoId && p.Anio == anio);
}
