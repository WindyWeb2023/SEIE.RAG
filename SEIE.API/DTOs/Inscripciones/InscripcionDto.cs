namespace SEIE.API.DTOs.Inscripciones;

public record InscripcionDto(
    int IdCurAlum,
    int IdAlumno,
    string NombreAlumno,
    int IdAula,
    string NombreCurso,
    string NombreDocente,
    string NombreModulo,
    string NombreLibro,
    string Turno,
    string Hora);
