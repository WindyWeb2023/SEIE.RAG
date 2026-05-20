namespace SEIE.API.DTOs.Alumnos;

public record AlumnoDto(
    int IdAlumno,
    string NombreAlum,
    string ApellidoAlumn,
    int CiAlum,
    string NombreGrado,
    string NombreFilial,
    string NombreIdioma,
    string NombreBeca,
    int DescuentoBeca,
    string Curso,
    string FechaInscripcion);
