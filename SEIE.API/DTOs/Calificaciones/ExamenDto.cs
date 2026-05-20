namespace SEIE.API.DTOs.Calificaciones;

public record ExamenDto(
    int IdExamen,
    int IdAlumno,
    string NombreAlumno,
    string Fecha,
    string Aula,
    decimal NotaLibro,
    decimal Ponderado,
    decimal PromGeneral,
    string? Observacion
);
