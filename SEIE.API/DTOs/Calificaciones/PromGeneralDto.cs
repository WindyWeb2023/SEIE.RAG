namespace SEIE.API.DTOs.Calificaciones;

public record PromGeneralDto(
    int IdPromGeneral,
    int IdAlumno,
    string NombreAlumno,
    decimal PromExa,
    decimal PromPrac,
    decimal PromGeneral,
    string? Observacion
);
