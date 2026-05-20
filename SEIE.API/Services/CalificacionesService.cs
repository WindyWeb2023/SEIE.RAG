using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.DTOs.Calificaciones;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class CalificacionesService : ICalificacionesService
{
    private readonly IPracticaRepository _repo;
    private readonly IExamenRepository _examenRepo;
    private readonly IPromGeneralRepository _promRepo;
    private readonly DataContext _db;
    // CHATBOT DESHABILITADO - Implementar en versión futura
    // private readonly IChatbotService _chatbot;

    public CalificacionesService(
        IPracticaRepository repo,
        IExamenRepository examenRepo,
        IPromGeneralRepository promRepo,
        DataContext db)
        // CHATBOT DESHABILITADO - Implementar en versión futura
        // IChatbotService chatbot)
    {
        _repo = repo;
        _examenRepo = examenRepo;
        _promRepo = promRepo;
        _db = db;
        // CHATBOT DESHABILITADO - Implementar en versión futura
        // _chatbot = chatbot;
    }

    public async Task<PracticaDto> CreatePracticaAsync(CrearPracticaDto dto)
    {
        ValidarNotas(dto.NotaPrac1, dto.NotaPrac2, dto.NotaPrac3, dto.NotaPrac4);

        // Verificar que el alumno existe
        var alumno = await _db.Alumnos.AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == dto.IdAlumno)
            ?? throw new DomainException($"Alumno con id {dto.IdAlumno} no encontrado.", 404);

        // Verificar que el curso (aula = id_aula como string) existe
        if (!int.TryParse(dto.Aula, out var idAula))
            throw new DomainException($"El valor de aula '{dto.Aula}' no es un identificador de curso válido.");

        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == idAula);
        if (!cursoExists)
            throw new DomainException($"Curso con id_aula '{dto.Aula}' no encontrado.", 404);

        var (promedio, ponderado) = Calcular(dto.NotaPrac1, dto.NotaPrac2, dto.NotaPrac3, dto.NotaPrac4);

        var practica = new Practica
        {
            IdAlumno = dto.IdAlumno,
            Aula = dto.Aula,
            NotaPrac1 = dto.NotaPrac1,
            NotaPrac2 = dto.NotaPrac2,
            NotaPrac3 = dto.NotaPrac3,
            NotaPrac4 = dto.NotaPrac4,
            Promedio = promedio,
            Ponderado = ponderado
        };

        var created = await _repo.CreateAsync(practica);
        created.Alumno = alumno;

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // if (int.TryParse(dto.Aula, out var idAulaIdx))
        // {
        //     var (prom, pond) = Calcular(dto.NotaPrac1, dto.NotaPrac2, dto.NotaPrac3, dto.NotaPrac4);
        //     await _chatbot.IndexarRegistroAsync(
        //         "calificacion",
        //         dto.IdAlumno,
        //         idAulaIdx,
        //         $"Práctica del alumno {alumno.NombreAlum} {alumno.ApellidoAlumn} en curso {dto.Aula}: " +
        //         $"notas {dto.NotaPrac1}, {dto.NotaPrac2}, {dto.NotaPrac3}, {dto.NotaPrac4} | " +
        //         $"promedio {prom} | ponderado {pond}");
        // }

        return MapToDto(created);
    }

    public async Task<PracticaDto> UpdatePracticaAsync(int id, ActualizarPracticaDto dto)
    {
        ValidarNotas(dto.NotaPrac1, dto.NotaPrac2, dto.NotaPrac3, dto.NotaPrac4);

        var practica = await _db.Practicas
            .Include(p => p.Alumno)
            .FirstOrDefaultAsync(p => p.IdPractica == id)
            ?? throw new DomainException($"Registro de práctica con id {id} no encontrado.", 404);

        practica.NotaPrac1 = dto.NotaPrac1;
        practica.NotaPrac2 = dto.NotaPrac2;
        practica.NotaPrac3 = dto.NotaPrac3;
        practica.NotaPrac4 = dto.NotaPrac4;

        var (promedio, ponderado) = Calcular(dto.NotaPrac1, dto.NotaPrac2, dto.NotaPrac3, dto.NotaPrac4);
        practica.Promedio = promedio;
        practica.Ponderado = ponderado;

        var updated = await _repo.UpdateAsync(practica);

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // if (int.TryParse(practica.Aula, out var idAulaIdx))
        // {
        //     var nombreAlumno = practica.Alumno is not null
        //         ? $"{practica.Alumno.NombreAlum} {practica.Alumno.ApellidoAlumn}"
        //         : $"Alumno {practica.IdAlumno}";
        //     await _chatbot.IndexarRegistroAsync(
        //         "calificacion",
        //         practica.IdAlumno,
        //         idAulaIdx,
        //         $"Práctica actualizada del alumno {nombreAlumno} en curso {practica.Aula}: " +
        //         $"notas {dto.NotaPrac1}, {dto.NotaPrac2}, {dto.NotaPrac3}, {dto.NotaPrac4} | " +
        //         $"promedio {practica.Promedio} | ponderado {practica.Ponderado}");
        // }

        return MapToDto(updated);
    }

    public async Task<List<PracticaDto>> GetPracticasByAlumnoYCursoAsync(int alumnoId, int cursoId)
    {
        // Verificar que el alumno existe
        var alumnoExists = await _db.Alumnos.AnyAsync(a => a.IdAlumno == alumnoId);
        if (!alumnoExists)
            throw new DomainException($"Alumno con id {alumnoId} no encontrado.", 404);

        // Verificar que el curso existe
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        // cursoId es el id_aula del Curso; Practica.Aula almacena ese valor como string
        var aula = cursoId.ToString();
        var practicas = await _repo.GetByAlumnoYAulaAsync(alumnoId, aula);

        return practicas.Select(MapToDto).ToList();
    }

    // ── Exámenes ───────────────────────────────────────────────────────────

    public async Task<ExamenDto> CreateExamenAsync(CrearExamenDto dto)
    {
        ValidarNotaExamen(dto.NotaLibro);

        // Verificar que el alumno existe
        var alumno = await _db.Alumnos.AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == dto.IdAlumno)
            ?? throw new DomainException($"Alumno con id {dto.IdAlumno} no encontrado.", 404);

        // Verificar que el docente existe
        var docenteExists = await _db.Docentes.AnyAsync(d => d.IdDocente == dto.IdDocente);
        if (!docenteExists)
            throw new DomainException($"Docente con id {dto.IdDocente} no encontrado.", 404);

        // Verificar que el curso (aula = id_aula como string) existe
        if (!int.TryParse(dto.Aula, out var idAula))
            throw new DomainException($"El valor de aula '{dto.Aula}' no es un identificador de curso válido.");

        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == idAula);
        if (!cursoExists)
            throw new DomainException($"Curso con id_aula '{dto.Aula}' no encontrado.", 404);

        var ponderado = CalcularPonderadoExamen(dto.NotaLibro);

        var examen = new Examen
        {
            IdDocente = dto.IdDocente,
            Fecha = dto.Fecha,
            Aula = dto.Aula,
            IdAlumno = dto.IdAlumno,
            NotaLibro = dto.NotaLibro,
            Ponderado = ponderado,
            Promedio = 0m,
            Observacion = null
        };

        var created = await _examenRepo.CreateAsync(examen);
        created.Alumno = alumno;

        // Calcular PromGeneral si existe práctica para el mismo alumno/aula
        await ActualizarPromGeneralAsync(dto.IdAlumno, dto.Aula, created);

        // Recargar para obtener el promedio general actualizado
        var examenActualizado = await _db.Examenes
            .Include(e => e.Alumno)
            .Include(e => e.PromGeneral)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdExamen == created.IdExamen)
            ?? created;

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // if (int.TryParse(dto.Aula, out var idAulaIdx))
        // {
        //     var pg = examenActualizado.PromGeneral;
        //     var contenido = $"Examen del alumno {alumno.NombreAlum} {alumno.ApellidoAlumn} en curso {dto.Aula}: " +
        //         $"nota libro {dto.NotaLibro} | ponderado {examenActualizado.Ponderado}";
        //     if (pg is not null)
        //         contenido += $" | prom. general {pg.PromGeneralVal} | observación {pg.Observacion}";
        //     await _chatbot.IndexarRegistroAsync("calificacion", dto.IdAlumno, idAulaIdx, contenido);
        // }

        return MapExamenToDto(examenActualizado);
    }

    public async Task<ExamenDto> UpdateExamenAsync(int id, ActualizarExamenDto dto)
    {
        ValidarNotaExamen(dto.NotaLibro);

        var examen = await _db.Examenes
            .Include(e => e.Alumno)
            .FirstOrDefaultAsync(e => e.IdExamen == id)
            ?? throw new DomainException($"Registro de examen con id {id} no encontrado.", 404);

        examen.NotaLibro = dto.NotaLibro;
        examen.Ponderado = CalcularPonderadoExamen(dto.NotaLibro);

        var updated = await _examenRepo.UpdateAsync(examen);

        // Recalcular PromGeneral si existe
        await ActualizarPromGeneralAsync(examen.IdAlumno, examen.Aula, updated);

        // Recargar para obtener el promedio general actualizado
        var examenActualizado = await _db.Examenes
            .Include(e => e.Alumno)
            .Include(e => e.PromGeneral)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdExamen == updated.IdExamen)
            ?? updated;

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // if (int.TryParse(examen.Aula, out var idAulaIdx))
        // {
        //     var pg = examenActualizado.PromGeneral;
        //     var nombreAlumno = examenActualizado.Alumno is not null
        //         ? $"{examenActualizado.Alumno.NombreAlum} {examenActualizado.Alumno.ApellidoAlumn}"
        //         : $"Alumno {examen.IdAlumno}";
        //     var contenido = $"Examen actualizado del alumno {nombreAlumno} en curso {examen.Aula}: " +
        //         $"nota libro {dto.NotaLibro} | ponderado {examenActualizado.Ponderado}";
        //     if (pg is not null)
        //         contenido += $" | prom. general {pg.PromGeneralVal} | observación {pg.Observacion}";
        //     await _chatbot.IndexarRegistroAsync("calificacion", examen.IdAlumno, idAulaIdx, contenido);
        // }

        return MapExamenToDto(examenActualizado);
    }

    public async Task<List<ExamenDto>> GetExamenesByAlumnoYCursoAsync(int alumnoId, int cursoId)
    {
        // Verificar que el alumno existe
        var alumnoExists = await _db.Alumnos.AnyAsync(a => a.IdAlumno == alumnoId);
        if (!alumnoExists)
            throw new DomainException($"Alumno con id {alumnoId} no encontrado.", 404);

        // Verificar que el curso existe
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var aula = cursoId.ToString();
        var examenes = await _db.Examenes
            .Include(e => e.Alumno)
            .Include(e => e.PromGeneral)
            .AsNoTracking()
            .Where(e => e.IdAlumno == alumnoId && e.Aula == aula)
            .ToListAsync();

        return examenes.Select(MapExamenToDto).ToList();
    }

    // ── Promedio General ───────────────────────────────────────────────────

    public async Task<PromGeneralDto?> GetPromGeneralByAlumnoYCursoAsync(int alumnoId, int cursoId)
    {
        // Verificar que el alumno existe
        var alumnoExists = await _db.Alumnos.AnyAsync(a => a.IdAlumno == alumnoId);
        if (!alumnoExists)
            throw new DomainException($"Alumno con id {alumnoId} no encontrado.", 404);

        // Verificar que el curso existe
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var aula = cursoId.ToString();
        var pg = await _promRepo.GetByAlumnoYAulaAsync(alumnoId, aula);
        return pg is null ? null : MapPromGeneralToDto(pg);
    }

    public async Task<List<PromGeneralDto>> GetPromGeneralByCursoAsync(int cursoId)
    {
        // Verificar que el curso existe
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var aula = cursoId.ToString();
        var lista = await _promRepo.GetByCursoAsync(aula);
        return lista.Select(MapPromGeneralToDto).ToList();
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static void ValidarNotas(decimal n1, decimal n2, decimal n3, decimal n4)
    {
        if (n1 < 0 || n1 > 100 ||
            n2 < 0 || n2 > 100 ||
            n3 < 0 || n3 > 100 ||
            n4 < 0 || n4 > 100)
        {
            throw new DomainException("Las notas deben estar en el rango [0, 100].");
        }
    }

    private static void ValidarNotaExamen(decimal nota)
    {
        if (nota < 0 || nota > 100)
            throw new DomainException("La nota del examen debe estar en el rango [0, 100].");
    }

    private static (decimal promedio, decimal ponderado) Calcular(decimal n1, decimal n2, decimal n3, decimal n4)
    {
        var promedio = Math.Round((n1 + n2 + n3 + n4) / 4m, 2);
        var ponderado = Math.Round(promedio * 0.05m, 2);
        return (promedio, ponderado);
    }

    private static decimal CalcularPonderadoExamen(decimal notaLibro)
        => Math.Round(notaLibro * 0.95m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Busca si existe una práctica para el mismo alumno/aula. Si existe, crea o actualiza el PromGeneral.
    /// </summary>
    private async Task ActualizarPromGeneralAsync(int alumnoId, string aula, Examen examen)
    {
        var practica = await _db.Practicas
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdAlumno == alumnoId && p.Aula == aula);

        if (practica is null)
            return;

        var promExa = examen.Ponderado;
        var promPrac = practica.Ponderado;
        var promGeneral = Math.Round(promPrac + promExa, 2, MidpointRounding.AwayFromZero);
        var observacion = promGeneral > 70m ? "Aprobado" : "Reprobado";

        // Buscar si ya existe un PromGeneral para este examen
        var existing = await _db.PromediosGenerales
            .FirstOrDefaultAsync(pg => pg.IdAlumno == alumnoId && pg.IdExamen == examen.IdExamen);

        if (existing is null)
        {
            var nuevo = new PromGeneral
            {
                IdAlumno = alumnoId,
                IdExamen = examen.IdExamen,
                IdPractica = practica.IdPractica,
                PromExa = promExa,
                PromPrac = promPrac,
                PromGeneralVal = promGeneral,
                Observacion = observacion
            };
            await _promRepo.CreateAsync(nuevo);
        }
        else
        {
            existing.IdPractica = practica.IdPractica;
            existing.PromExa = promExa;
            existing.PromPrac = promPrac;
            existing.PromGeneralVal = promGeneral;
            existing.Observacion = observacion;
            await _promRepo.UpdateAsync(existing);
        }
    }

    private static PracticaDto MapToDto(Practica p)
    {
        var nombreAlumno = p.Alumno is not null
            ? $"{p.Alumno.NombreAlum} {p.Alumno.ApellidoAlumn}"
            : string.Empty;

        return new PracticaDto(
            p.IdPractica,
            p.IdAlumno,
            nombreAlumno,
            p.Aula,
            p.NotaPrac1,
            p.NotaPrac2,
            p.NotaPrac3,
            p.NotaPrac4,
            p.Promedio,
            p.Ponderado
        );
    }

    private static ExamenDto MapExamenToDto(Examen e)
    {
        var nombreAlumno = e.Alumno is not null
            ? $"{e.Alumno.NombreAlum} {e.Alumno.ApellidoAlumn}"
            : string.Empty;

        var promGeneral = e.PromGeneral?.PromGeneralVal ?? 0m;
        var observacion = e.PromGeneral?.Observacion ?? e.Observacion;

        return new ExamenDto(
            e.IdExamen,
            e.IdAlumno,
            nombreAlumno,
            e.Fecha,
            e.Aula,
            e.NotaLibro,
            e.Ponderado,
            promGeneral,
            observacion
        );
    }

    private static PromGeneralDto MapPromGeneralToDto(PromGeneral pg)
    {
        var nombreAlumno = pg.Alumno is not null
            ? $"{pg.Alumno.NombreAlum} {pg.Alumno.ApellidoAlumn}"
            : string.Empty;

        return new PromGeneralDto(
            pg.IdPromGeneral,
            pg.IdAlumno,
            nombreAlumno,
            pg.PromExa,
            pg.PromPrac,
            pg.PromGeneralVal,
            pg.Observacion
        );
    }
}
