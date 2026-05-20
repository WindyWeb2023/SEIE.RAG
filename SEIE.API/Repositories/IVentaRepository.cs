using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IVentaRepository
{
    Task<Venta> CreateAsync(Venta venta);
    Task<IEnumerable<Venta>> GetByAlumnoAsync(int alumnoId);
    Task<IEnumerable<Venta>> GetReporteAsync(string? fechaInicio, string? fechaFin);
}
