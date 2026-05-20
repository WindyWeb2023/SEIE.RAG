using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.DTOs.Asistencia;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class AsistenciaService : IAsistenciaService
{
    private readonly IAsistenciaRepository _repo;
    private readonly DataContext _db;
    // CHATBOT DESHABILITADO - Implementar en versión futura
    // private readonly IChatbotService _chatbot;

    public AsistenciaService(IAsistenciaRepository repo, DataContext db)
    {
        _repo = repo;
        _db = db;
        // _chatbot = chatbot;
    }

    public async Task<AsistenciaDto> CreateAsync(CrearAsistenciaDto dto)
    {
        // Verificar que el alumno existe
        var alumno = await _db.Alumnos.AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == dto.IdAlumno)
            ?? throw new DomainException($"Alumno con id {dto.IdAlumno} no encontrado.", 404);

        // Verificar que el curso (aula) existe — Asistencia.Aula es el string Curso.Aula
        var curso = await _db.Cursos.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Aula == dto.Aula)
            ?? throw new DomainException($"Curso con aula '{dto.Aula}' no encontrado.", 404);

        // Verificar que el alumno tiene inscripción activa en el curso
        var tieneInscripcion = await _db.CurAlums.AnyAsync(
            ca => ca.IdAlumno == dto.IdAlumno && ca.IdAula == curso.IdAula);

        if (!tieneInscripcion)
            throw new DomainException(
                $"El alumno con id {dto.IdAlumno} no tiene una inscripción activa en el curso '{dto.Aula}'.");

        var asistencia = new Asistencia
        {
            IdDocente = dto.IdDocente,
            Fecha = dto.Fecha,
            Aula = dto.Aula,
            IdAlumno = dto.IdAlumno,
            Clase1 = dto.Clase1,
            Clase2 = dto.Clase2,
            Clase3 = dto.Clase3,
            Clase4 = dto.Clase4,
            Clase5 = dto.Clase5,
            Clase6 = dto.Clase6,
            Clase7 = dto.Clase7,
            Clase8 = dto.Clase8,
            Clase9 = dto.Clase9,
            Clase10 = dto.Clase10,
            Clase11 = dto.Clase11,
            Clase12 = dto.Clase12,
            Clase13 = dto.Clase13,
            Clase14 = dto.Clase14,
            Clase15 = dto.Clase15
        };

        var created = await _repo.CreateAsync(asistencia);

        // Recargar con navegación para obtener el nombre del alumno
        created.Alumno = alumno;

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // var clasesCont = new[] { asistencia.Clase1, asistencia.Clase2, asistencia.Clase3, asistencia.Clase4, asistencia.Clase5,
        //     asistencia.Clase6, asistencia.Clase7, asistencia.Clase8, asistencia.Clase9, asistencia.Clase10,
        //     asistencia.Clase11, asistencia.Clase12, asistencia.Clase13, asistencia.Clase14, asistencia.Clase15 };
        // var presentesCont = clasesCont.Count(c => string.Equals(c, "Presente", StringComparison.OrdinalIgnoreCase));
        // var porcentajeCont = Math.Round((decimal)presentesCont / 15 * 100, 2);
        // await _chatbot.IndexarRegistroAsync(
        //     "asistencia",
        //     dto.IdAlumno,
        //     curso.IdAula,
        //     $"Asistencia del alumno {alumno.NombreAlum} {alumno.ApellidoAlumn} en aula {dto.Aula}: " +
        //     $"{presentesCont}/15 clases presentes | porcentaje {porcentajeCont}%");

        return MapToDto(created);
    }

    public async Task<AsistenciaDto> UpdateAsync(int id, ActualizarAsistenciaDto dto)
    {
        var asistencia = await _db.Asistencias
            .Include(a => a.Alumno)
            .FirstOrDefaultAsync(a => a.IdClase == id)
            ?? throw new DomainException($"Registro de asistencia con id {id} no encontrado.", 404);

        asistencia.Clase1 = dto.Clase1;
        asistencia.Clase2 = dto.Clase2;
        asistencia.Clase3 = dto.Clase3;
        asistencia.Clase4 = dto.Clase4;
        asistencia.Clase5 = dto.Clase5;
        asistencia.Clase6 = dto.Clase6;
        asistencia.Clase7 = dto.Clase7;
        asistencia.Clase8 = dto.Clase8;
        asistencia.Clase9 = dto.Clase9;
        asistencia.Clase10 = dto.Clase10;
        asistencia.Clase11 = dto.Clase11;
        asistencia.Clase12 = dto.Clase12;
        asistencia.Clase13 = dto.Clase13;
        asistencia.Clase14 = dto.Clase14;
        asistencia.Clase15 = dto.Clase15;

        var updated = await _repo.UpdateAsync(asistencia);

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // var clasesUpd = new[] { dto.Clase1, dto.Clase2, dto.Clase3, dto.Clase4, dto.Clase5,
        //     dto.Clase6, dto.Clase7, dto.Clase8, dto.Clase9, dto.Clase10,
        //     dto.Clase11, dto.Clase12, dto.Clase13, dto.Clase14, dto.Clase15 };
        // var presentesUpd = clasesUpd.Count(c => string.Equals(c, "Presente", StringComparison.OrdinalIgnoreCase));
        // var porcentajeUpd = Math.Round((decimal)presentesUpd / 15 * 100, 2);
        // var nombreAlumnoUpd = asistencia.Alumno is not null
        //     ? $"{asistencia.Alumno.NombreAlum} {asistencia.Alumno.ApellidoAlumn}"
        //     : $"Alumno {asistencia.IdAlumno}";
        // // Obtener idAula desde el aula string
        // var cursoUpd = await _db.Cursos.AsNoTracking().FirstOrDefaultAsync(c => c.Aula == asistencia.Aula);
        // await _chatbot.IndexarRegistroAsync(
        //     "asistencia",
        //     asistencia.IdAlumno,
        //     cursoUpd?.IdAula,
        //     $"Asistencia actualizada del alumno {nombreAlumnoUpd} en aula {asistencia.Aula}: " +
        //     $"{presentesUpd}/15 clases presentes | porcentaje {porcentajeUpd}%");

        return MapToDto(updated);
    }

    public async Task<AsistenciaDto> GetByAlumnoYCursoAsync(int alumnoId, int cursoId)
    {
        // Verificar que el alumno existe
        var alumnoExists = await _db.Alumnos.AnyAsync(a => a.IdAlumno == alumnoId);
        if (!alumnoExists)
            throw new DomainException($"Alumno con id {alumnoId} no encontrado.", 404);

        // Verificar que el curso existe
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var asistencia = await _repo.GetByAlumnoYCursoAsync(alumnoId, cursoId)
            ?? throw new DomainException(
                $"No se encontró registro de asistencia para el alumno {alumnoId} en el curso {cursoId}.", 404);

        return MapToDto(asistencia);
    }

    public async Task<List<AsistenciaDto>> GetByCursoAsync(int cursoId)
    {
        // Verificar que el curso existe
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var asistencias = await _repo.GetByCursoAsync(cursoId);

        // Ordenar de mayor a menor porcentaje de asistencia
        return asistencias
            .Select(MapToDto)
            .OrderByDescending(a => a.PorcentajeAsistencia)
            .ToList();
    }

    /// <summary>
    /// Calcula el porcentaje de asistencia: clases con estado "Presente" / 15 × 100.
    /// </summary>
    private static decimal CalcularPorcentaje(Asistencia a)
    {
        var clases = new[]
        {
            a.Clase1, a.Clase2, a.Clase3, a.Clase4, a.Clase5,
            a.Clase6, a.Clase7, a.Clase8, a.Clase9, a.Clase10,
            a.Clase11, a.Clase12, a.Clase13, a.Clase14, a.Clase15
        };

        var presentes = clases.Count(c =>
            string.Equals(c, "Presente", StringComparison.OrdinalIgnoreCase));

        return Math.Round((decimal)presentes / 15 * 100, 2);
    }

    private static AsistenciaDto MapToDto(Asistencia a)
    {
        var clases = new[]
        {
            a.Clase1 ?? string.Empty,
            a.Clase2 ?? string.Empty,
            a.Clase3 ?? string.Empty,
            a.Clase4 ?? string.Empty,
            a.Clase5 ?? string.Empty,
            a.Clase6 ?? string.Empty,
            a.Clase7 ?? string.Empty,
            a.Clase8 ?? string.Empty,
            a.Clase9 ?? string.Empty,
            a.Clase10 ?? string.Empty,
            a.Clase11 ?? string.Empty,
            a.Clase12 ?? string.Empty,
            a.Clase13 ?? string.Empty,
            a.Clase14 ?? string.Empty,
            a.Clase15 ?? string.Empty
        };

        var nombreAlumno = a.Alumno is not null
            ? $"{a.Alumno.NombreAlum} {a.Alumno.ApellidoAlumn}"
            : string.Empty;

        return new AsistenciaDto(
            a.IdClase,
            a.Fecha,
            a.Aula,
            a.IdAlumno,
            nombreAlumno,
            clases,
            CalcularPorcentaje(a)
        );
    }
}
