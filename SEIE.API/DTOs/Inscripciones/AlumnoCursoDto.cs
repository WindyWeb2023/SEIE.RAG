namespace SEIE.API.DTOs.Inscripciones;

public record AlumnoCursoDto(
    int IdCurAlum,
    int IdAlumno,
    string NombreCompleto,
    int Ci,
    string NombreFilial);
