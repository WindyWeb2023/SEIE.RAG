namespace SEIE.API.DTOs.Alumnos;

public record ActualizarAlumnoDto(
    string NombreAlum,
    string ApellidoAlumn,
    int CiAlum,
    int IdGrado,
    int Telefono,
    int IdFilial,
    int Matricula,
    string FechaInscripcion,
    int? IdBeca,
    string Curso,
    int IdIdioma);
