namespace SEIE.API.DTOs.Cursos;

public record CursoDto(
    int IdAula,
    string NombreCurso,
    string Aula,
    int IdDocente,
    string NombreDocente,
    string NombreModulo,
    string NombreLibro,
    string Turno,
    string Hora,
    string FechaIni,
    string FechaFin,
    int Capacidad,
    int AlumnosInscritos,
    int CuposDisponibles);
