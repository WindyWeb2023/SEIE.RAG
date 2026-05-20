namespace SEIE.API.DTOs.Cursos;

public record ActualizarCursoDto(
    int IdDocente,
    string IdModulo,
    int IdLibro,
    int IdHorario,
    string NombreCurso,
    string Aula,
    string FechaIni,
    string FechaFin,
    int Capacidad);
