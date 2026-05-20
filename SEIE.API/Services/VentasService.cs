using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.DTOs.Ventas;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class VentasService : IVentasService
{
    private readonly IVentaRepository _repo;
    private readonly DataContext _db;

    public VentasService(IVentaRepository repo, DataContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<VentaDto> CreateVentaAsync(CrearVentaDto dto)
    {
        // Validar que el libro existe
        var libro = await _db.Libros
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.IdLibro == dto.IdLibro)
            ?? throw new DomainException($"El libro con id {dto.IdLibro} no existe.", 400);

        // Validar que el alumno existe
        var alumno = await _db.Alumnos
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == dto.IdAlumno)
            ?? throw new DomainException($"El alumno con id {dto.IdAlumno} no existe.", 404);

        // Calcular total automáticamente
        var total = dto.Precio * dto.Cantidad;

        var venta = new Venta
        {
            UsuarioRegistra = dto.UsuarioRegistra,
            IdAlumno = dto.IdAlumno,
            IdLibro = dto.IdLibro,
            Fecha = dto.Fecha,
            Anio = dto.Anio,
            Precio = dto.Precio,
            Cantidad = dto.Cantidad,
            Total = total
        };

        var created = await _repo.CreateAsync(venta);
        created.Alumno = alumno;
        created.Libro = libro;

        return MapToDto(created);
    }

    public async Task<IEnumerable<VentaDto>> GetByAlumnoAsync(int alumnoId)
    {
        var ventas = await _repo.GetByAlumnoAsync(alumnoId);
        return ventas.Select(MapToDto);
    }

    public async Task<ReporteVentasDto> GetReporteAsync(string? fechaInicio, string? fechaFin)
    {
        var ventas = await _repo.GetReporteAsync(fechaInicio, fechaFin);
        var ventasList = ventas.ToList();

        var items = ventasList.Select(v => new ReporteVentaItemDto(
            v.IdVenta,
            $"{v.Alumno?.NombreAlum ?? string.Empty} {v.Alumno?.ApellidoAlumn ?? string.Empty}".Trim(),
            v.Libro?.NombreLibro ?? string.Empty,
            v.Fecha ?? string.Empty,
            v.Cantidad,
            v.Total
        ));

        var granTotal = ventasList.Sum(v => v.Total);

        return new ReporteVentasDto(items, granTotal);
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static VentaDto MapToDto(Venta v) => new(
        v.IdVenta,
        $"{v.Alumno?.NombreAlum ?? string.Empty} {v.Alumno?.ApellidoAlumn ?? string.Empty}".Trim(),
        v.Libro?.NombreLibro ?? string.Empty,
        v.Fecha ?? string.Empty,
        v.Anio ?? string.Empty,
        v.Precio,
        v.Cantidad,
        v.Total
    );
}
