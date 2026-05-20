namespace SEIE.API.DTOs.Asistencia;

public record AsistenciaDto(
    int IdClase,
    string Fecha,
    string Aula,
    int IdAlumno,
    string NombreAlumno,
    string[] Clases,
    decimal PorcentajeAsistencia
);
