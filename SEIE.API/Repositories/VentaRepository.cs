using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class VentaRepository : IVentaRepository
{
    private readonly DataContext _db;

    public VentaRepository(DataContext db)
    {
        _db = db;
    }

    public async Task<Venta> CreateAsync(Venta venta)
    {
        _db.Ventas.Add(venta);
        await _db.SaveChangesAsync();
        return venta;
    }

    public async Task<IEnumerable<Venta>> GetByAlumnoAsync(int alumnoId)
        => await _db.Ventas
            .Include(v => v.Alumno)
            .Include(v => v.Libro)
            .AsNoTracking()
            .Where(v => v.IdAlumno == alumnoId)
            .ToListAsync();

    public async Task<IEnumerable<Venta>> GetReporteAsync(string? fechaInicio, string? fechaFin)
    {
        var query = _db.Ventas
            .Include(v => v.Alumno)
            .Include(v => v.Libro)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(fechaInicio))
            query = query.Where(v => string.Compare(v.Fecha, fechaInicio) >= 0);

        if (!string.IsNullOrWhiteSpace(fechaFin))
            query = query.Where(v => string.Compare(v.Fecha, fechaFin) <= 0);

        return await query.ToListAsync();
    }
}
