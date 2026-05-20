using SEIE.API.DTOs.Cursos;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class CursosService : ICursosService
{
    private readonly ICursoRepository _repo;

    public CursosService(ICursoRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CursoDto>> GetAllAsync()
    {
        var cursos = await _repo.GetAllAsync();
        return cursos.Select(MapToDto);
    }

    public async Task<CursoDto> GetByIdAsync(int id)
    {
        var curso = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Curso con id {id} no encontrado.", 404);
        return MapToDto(curso);
    }

    public async Task<CursoDto> CreateAsync(CrearCursoDto dto)
    {
        ValidarFechas(dto.FechaIni, dto.FechaFin);

        var curso = new Curso
        {
            IdDocente = dto.IdDocente,
            IdModulo = dto.IdModulo,
            IdLibro = dto.IdLibro,
            IdHorario = dto.IdHorario,
            NombreCurso = dto.NombreCurso,
            Aula = dto.Aula,
            FechaIni = dto.FechaIni,
            FechaFin = dto.FechaFin,
            Capacidad = dto.Capacidad
        };

        var created = await _repo.CreateAsync(curso);
        var withNav = await _repo.GetByIdAsync(created.IdAula)!;
        return MapToDto(withNav!);
    }

    public async Task<CursoDto> UpdateAsync(int id, ActualizarCursoDto dto)
    {
        var existing = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Curso con id {id} no encontrado.", 404);

        ValidarFechas(dto.FechaIni, dto.FechaFin);

        var tracked = new Curso
        {
            IdAula = id,
            IdDocente = dto.IdDocente,
            IdModulo = dto.IdModulo,
            IdLibro = dto.IdLibro,
            IdHorario = dto.IdHorario,
            NombreCurso = dto.NombreCurso,
            Aula = dto.Aula,
            FechaIni = dto.FechaIni,
            FechaFin = dto.FechaFin,
            Capacidad = dto.Capacidad
        };

        await _repo.UpdateAsync(tracked);
        var updated = await _repo.GetByIdAsync(id)!;
        return MapToDto(updated!);
    }

    private static void ValidarFechas(string fechaIni, string fechaFin)
    {
        if (!DateTime.TryParse(fechaIni, out var ini) || !DateTime.TryParse(fechaFin, out var fin))
            throw new DomainException("Las fechas proporcionadas no tienen un formato válido.", 400);

        if (fin < ini)
            throw new DomainException("La fecha de fin no puede ser anterior a la fecha de inicio.", 400);
    }

    private static CursoDto MapToDto(Curso c)
    {
        var inscritos = c.Inscripciones?.Count ?? 0;
        var cupos = c.Capacidad - inscritos;

        return new CursoDto(
            c.IdAula,
            c.NombreCurso,
            c.Aula,
            c.IdDocente,
            c.Docente is not null
                ? $"{c.Docente.NombreDoc} {c.Docente.ApellidoDoc}"
                : string.Empty,
            c.Modulo?.NombreModulo ?? string.Empty,
            c.Libro?.NombreLibro ?? string.Empty,
            c.Horario?.Turno ?? string.Empty,
            c.Horario?.Hora ?? string.Empty,
            c.FechaIni,
            c.FechaFin,
            c.Capacidad,
            inscritos,
            cupos);
    }
}
