using SEIE.API.DTOs.Alumnos;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class AlumnosService : IAlumnosService
{
    private readonly IAlumnoRepository _repo;
    private const int MaxTamanoPagina = 50;

    public AlumnosService(IAlumnoRepository repo)
    {
        _repo = repo;
    }

    public async Task<AlumnoPaginadoDto> GetPaginadoAsync(int pagina, int tamanoPagina)
    {
        if (tamanoPagina > MaxTamanoPagina)
            tamanoPagina = MaxTamanoPagina;

        if (pagina < 1) pagina = 1;

        var (items, total) = await _repo.GetPaginadoAsync(pagina, tamanoPagina);

        var dtos = items.Select(MapToDto).ToList();
        return new AlumnoPaginadoDto(dtos, total, pagina, tamanoPagina);
    }

    public async Task<AlumnoDto> GetByIdAsync(int id)
    {
        var alumno = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Alumno con id {id} no encontrado.", 404);
        return MapToDto(alumno);
    }

    public async Task<AlumnoDto> GetByCiAsync(int ci)
    {
        var alumno = await _repo.GetByCiAsync(ci)
            ?? throw new DomainException($"Alumno con CI {ci} no encontrado.", 404);
        return MapToDto(alumno);
    }

    public async Task<AlumnoDto> CreateAsync(CrearAlumnoDto dto)
    {
        if (await _repo.ExisteCiAsync(dto.CiAlum))
            throw new DomainException($"Ya existe un alumno con el CI {dto.CiAlum}.", 409);

        var alumno = new Alumno
        {
            NombreAlum = dto.NombreAlum,
            ApellidoAlumn = dto.ApellidoAlumn,
            CiAlum = dto.CiAlum,
            IdGrado = dto.IdGrado,
            Telefono = dto.Telefono,
            IdFilial = dto.IdFilial,
            Matricula = dto.Matricula,
            FechaInscripcion = dto.FechaInscripcion,
            IdBeca = (dto.IdBeca == 0) ? null : dto.IdBeca,
            Curso = dto.Curso,
            IdIdioma = dto.IdIdioma,
            IdRol = 1 // Rol Alumno
        };

        var created = await _repo.CreateAsync(alumno);
        var withNav = await _repo.GetByIdAsync(created.IdAlumno)!;
        return MapToDto(withNav!);
    }

    public async Task<AlumnoDto> UpdateAsync(int id, ActualizarAlumnoDto dto)
    {
        var alumno = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Alumno con id {id} no encontrado.", 404);

        if (await _repo.ExisteCiAsync(dto.CiAlum, id))
            throw new DomainException($"Ya existe un alumno con el CI {dto.CiAlum}.", 409);

        // GetByIdAsync uses AsNoTracking, so we need a tracked entity for update
        var tracked = new Alumno
        {
            IdAlumno = id,
            NombreAlum = dto.NombreAlum,
            ApellidoAlumn = dto.ApellidoAlumn,
            CiAlum = dto.CiAlum,
            IdGrado = dto.IdGrado,
            Telefono = dto.Telefono,
            IdFilial = dto.IdFilial,
            Matricula = dto.Matricula,
            FechaInscripcion = dto.FechaInscripcion,
            IdBeca = (dto.IdBeca == 0) ? null : dto.IdBeca,
            Curso = dto.Curso,
            IdIdioma = dto.IdIdioma,
            IdRol = alumno.IdRol
        };

        await _repo.UpdateAsync(tracked);
        var updated = await _repo.GetByIdAsync(id)!;
        return MapToDto(updated!);
    }

    public async Task DeleteAsync(int id)
    {
        var alumno = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Alumno con id {id} no encontrado.", 404);

        if (await _repo.TieneInscripcionesActivasAsync(id))
            throw new DomainException(
                $"El alumno con id {id} tiene inscripciones activas y no puede ser eliminado.", 409);

        await _repo.DeleteAsync(id);
    }

    private static AlumnoDto MapToDto(Alumno a) => new(
        a.IdAlumno,
        a.NombreAlum,
        a.ApellidoAlumn,
        a.CiAlum,
        a.Grado?.NombreGrado ?? string.Empty,
        a.Filial?.NombreFilial ?? string.Empty,
        a.Idioma?.NombreIdioma ?? string.Empty,
        a.Beca?.NombreBeca ?? string.Empty,
        a.Beca?.Descuento ?? 0,
        a.Curso,
        a.FechaInscripcion);
}
