using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.DTOs.Reportes;
using SEIE.API.Exceptions;

namespace SEIE.API.Services;

public class ReportesService : IReportesService
{
    private readonly DataContext _db;

    public ReportesService(DataContext db)
    {
        _db = db;
    }

    // ── Reporte de alumnos por filial ──────────────────────────────────────
    public async Task<IList<ReporteAlumnosDto>> GetAlumnosPorFilialAsync(int filialId)
    {
        var filialExists = await _db.Filiales.AnyAsync(f => f.IdFilial == filialId);
        if (!filialExists)
            throw new DomainException($"Filial con id {filialId} no encontrada.", 404);

        var alumnos = await _db.Alumnos
            .Include(a => a.Idioma)
            .Include(a => a.Beca)
            .AsNoTracking()
            .Where(a => a.IdFilial == filialId)
            .OrderBy(a => a.ApellidoAlumn)
            .ThenBy(a => a.NombreAlum)
            .ToListAsync();

        return alumnos.Select(a => new ReporteAlumnosDto(
            a.IdAlumno,
            $"{a.NombreAlum} {a.ApellidoAlumn}",
            a.CiAlum,
            a.Idioma?.NombreIdioma ?? string.Empty,
            a.Beca?.NombreBeca ?? string.Empty,
            a.Curso
        )).ToList();
    }

    // ── Reporte de calificaciones por curso ────────────────────────────────
    public async Task<IList<ReporteCalificacionesDto>> GetCalificacionesPorCursoAsync(int cursoId)
    {
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var aula = cursoId.ToString();

        // Obtener todos los promedios generales del curso (incluye práctica y examen)
        var promedios = await _db.PromediosGenerales
            .Include(pg => pg.Alumno)
            .Include(pg => pg.Practica)
            .Include(pg => pg.Examen)
            .AsNoTracking()
            .Where(pg => pg.Practica != null && pg.Practica.Aula == aula)
            .OrderBy(pg => pg.Alumno!.ApellidoAlumn)
            .ThenBy(pg => pg.Alumno!.NombreAlum)
            .ToListAsync();

        return promedios.Select(pg =>
        {
            var p = pg.Practica!;
            var e = pg.Examen!;
            var nombreCompleto = pg.Alumno is not null
                ? $"{pg.Alumno.NombreAlum} {pg.Alumno.ApellidoAlumn}"
                : string.Empty;

            return new ReporteCalificacionesDto(
                pg.IdAlumno,
                nombreCompleto,
                p.Aula,
                p.NotaPrac1,
                p.NotaPrac2,
                p.NotaPrac3,
                p.NotaPrac4,
                p.Promedio,
                p.Ponderado,
                e.NotaLibro,
                e.Ponderado,
                pg.PromGeneralVal,
                pg.Observacion
            );
        }).ToList();
    }

    // ── Reporte de asistencia por curso ────────────────────────────────────
    public async Task<IList<ReporteAsistenciaDto>> GetAsistenciaPorCursoAsync(int cursoId)
    {
        var curso = await _db.Cursos.AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdAula == cursoId)
            ?? throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var asistencias = await _db.Asistencias
            .Include(a => a.Alumno)
            .AsNoTracking()
            .Where(a => a.Aula == curso.Aula)
            .OrderBy(a => a.Alumno!.ApellidoAlumn)
            .ThenBy(a => a.Alumno!.NombreAlum)
            .ToListAsync();

        return asistencias.Select(a =>
        {
            var clases = new[]
            {
                a.Clase1, a.Clase2, a.Clase3, a.Clase4, a.Clase5,
                a.Clase6, a.Clase7, a.Clase8, a.Clase9, a.Clase10,
                a.Clase11, a.Clase12, a.Clase13, a.Clase14, a.Clase15
            };

            var presentes = clases.Count(c =>
                string.Equals(c, "Presente", StringComparison.OrdinalIgnoreCase));
            var porcentaje = Math.Round((decimal)presentes / 15 * 100, 2);

            var nombreCompleto = a.Alumno is not null
                ? $"{a.Alumno.NombreAlum} {a.Alumno.ApellidoAlumn}"
                : string.Empty;

            return new ReporteAsistenciaDto(
                a.IdAlumno,
                nombreCompleto,
                a.Aula,
                a.Clase1, a.Clase2, a.Clase3, a.Clase4, a.Clase5,
                a.Clase6, a.Clase7, a.Clase8, a.Clase9, a.Clase10,
                a.Clase11, a.Clase12, a.Clase13, a.Clase14, a.Clase15,
                porcentaje
            );
        }).ToList();
    }

    // ── Reporte de pensiones por año ───────────────────────────────────────
    public async Task<IList<ReportePensionesDto>> GetPensionesPorAnioAsync(string anio)
    {
        var pensiones = await _db.Pensiones
            .Include(p => p.Alumno)
            .AsNoTracking()
            .Where(p => p.Anio == anio)
            .OrderBy(p => p.Alumno!.ApellidoAlumn)
            .ThenBy(p => p.Alumno!.NombreAlum)
            .ToListAsync();

        return pensiones.Select(p => new ReportePensionesDto(
            p.IdAlumno,
            p.Alumno is not null
                ? $"{p.Alumno.NombreAlum} {p.Alumno.ApellidoAlumn}"
                : string.Empty,
            p.CiAlum,
            p.Anio,
            p.Febrero,
            p.Marzo,
            p.Abril,
            p.Mayo,
            p.Junio,
            p.Julio,
            p.Agosto,
            p.Septiembre,
            p.Octubre,
            p.Noviembre,
            p.Monto,
            p.Total
        )).ToList();
    }

    // ── Reporte de ventas por rango de fechas ──────────────────────────────
    public async Task<ReporteVentasDto> GetVentasAsync(string? fechaInicio, string? fechaFin)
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

        var ventas = await query
            .OrderBy(v => v.Fecha)
            .ToListAsync();

        var items = ventas.Select(v => new ReporteVentaItemDto(
            v.IdVenta,
            v.Alumno is not null
                ? $"{v.Alumno.NombreAlum} {v.Alumno.ApellidoAlumn}"
                : string.Empty,
            v.Libro?.NombreLibro ?? string.Empty,
            v.Fecha,
            v.Cantidad,
            v.Precio,
            v.Total
        )).ToList();

        var granTotal = ventas.Sum(v => v.Total);

        return new ReporteVentasDto(items, granTotal);
    }

    // ── Reporte de docentes con cursos asignados ───────────────────────────
    public async Task<IList<ReporteDocentesDto>> GetDocentesAsync()
    {
        var docentes = await _db.Docentes
            .Include(d => d.Filial)
            .Include(d => d.Grado)
            .Include(d => d.Cursos)
            .AsNoTracking()
            .OrderBy(d => d.ApellidoDoc)
            .ThenBy(d => d.NombreDoc)
            .ToListAsync();

        return docentes.Select(d => new ReporteDocentesDto(
            d.IdDocente,
            $"{d.NombreDoc} {d.ApellidoDoc}",
            d.Ci,
            d.Filial?.NombreFilial ?? string.Empty,
            d.Grado?.NombreGrado ?? string.Empty,
            d.Cursos.Select(c => c.NombreCurso).ToList()
        )).ToList();
    }
}
