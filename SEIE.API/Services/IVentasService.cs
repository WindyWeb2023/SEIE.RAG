using SEIE.API.DTOs.Ventas;

namespace SEIE.API.Services;

public interface IVentasService
{
    Task<VentaDto> CreateVentaAsync(CrearVentaDto dto);
    Task<IEnumerable<VentaDto>> GetByAlumnoAsync(int alumnoId);
    Task<ReporteVentasDto> GetReporteAsync(string? fechaInicio, string? fechaFin);
}
