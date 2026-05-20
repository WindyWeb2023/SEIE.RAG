using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.DTOs.Inscripciones;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class InscripcionesService : IInscripcionesService
{
    private readonly IInscripcionRepository _repo;
    private readonly DataContext _db;

    public InscripcionesService(IInscripcionRepository repo, DataContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<InscripcionDto> CreateAsync(CrearInscripcionDto dto)
    {
        // Verify alumno exists
        var alumno = await _db.Alumnos.AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == dto.IdAlumno)
            ?? throw new DomainException($"Alumno con id {dto.IdAlumno} no encontrado.", 404);

        // Verify curso exists with navigation properties
        var curso = await _db.Cursos
            .Include(c => c.Docente)
            .Include(c => c.Modulo)
            .Include(c => c.Libro)
            .Include(c => c.Horario)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdAula == dto.IdAula)
            ?? throw new DomainException($"Curso con id {dto.IdAula} no encontrado.", 404);

        // Check for duplicate enrollment
        if (await _repo.ExisteInscripcionAsync(dto.IdAlumno, dto.IdAula))
            throw new DomainException(
                $"El alumno ya está inscrito en este curso.", 409);

        // Check capacity
        var inscritos = await _repo.ContarInscritosAsync(dto.IdAula);
        if (inscritos >= curso.Capacidad)
            throw new DomainException(
                $"El curso ha alcanzado su capacidad máxima de {curso.Capacidad} alumnos.", 409);

        var inscripcion = new CurAlum
        {
            IdAlumno = dto.IdAlumno,
            IdAula = dto.IdAula,
            Contador = 0
        };

        var created = await _repo.CreateAsync(inscripcion);

        return MapToInscripcionDto(created, alumno, curso);
    }

    public async Task<List<InscripcionDto>> GetByAlumnoAsync(int alumnoId)
    {
        // Verify alumno exists
        var alumnoExists = await _db.Alumnos.AnyAsync(a => a.IdAlumno == alumnoId);
        if (!alumnoExists)
            throw new DomainException($"Alumno con id {alumnoId} no encontrado.", 404);

        var inscripciones = await _repo.GetByAlumnoAsync(alumnoId);
        return inscripciones.Select(i => MapToInscripcionDto(i, i.Alumno!, i.Curso!)).ToList();
    }

    public async Task<List<AlumnoCursoDto>> GetByCursoAsync(int cursoId)
    {
        // Verify curso exists
        var cursoExists = await _db.Cursos.AnyAsync(c => c.IdAula == cursoId);
        if (!cursoExists)
            throw new DomainException($"Curso con id {cursoId} no encontrado.", 404);

        var inscripciones = await _repo.GetByCursoAsync(cursoId);
        return inscripciones.Select(MapToAlumnoCursoDto).ToList();
    }

    private static InscripcionDto MapToInscripcionDto(CurAlum i, Alumno alumno, Curso curso) => new(
        i.IdCurAlum,
        i.IdAlumno,
        $"{alumno.NombreAlum} {alumno.ApellidoAlumn}",
        i.IdAula,
        curso.NombreCurso,
        curso.Docente is not null
            ? $"{curso.Docente.NombreDoc} {curso.Docente.ApellidoDoc}"
            : string.Empty,
        curso.Modulo?.NombreModulo ?? string.Empty,
        curso.Libro?.NombreLibro ?? string.Empty,
        curso.Horario?.Turno ?? string.Empty,
        curso.Horario?.Hora ?? string.Empty);

    private static AlumnoCursoDto MapToAlumnoCursoDto(CurAlum i) => new(
        i.IdCurAlum,
        i.IdAlumno,
        $"{i.Alumno!.NombreAlum} {i.Alumno.ApellidoAlumn}",
        i.Alumno.CiAlum,
        i.Alumno.Filial?.NombreFilial ?? string.Empty);
}
