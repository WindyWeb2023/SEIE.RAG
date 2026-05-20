namespace SEIE.API.DTOs.Reportes;

public record ReporteCalificacionesDto(
    int IdAlumno,
    string NombreCompleto,
    string Aula,
    // Notas de práctica
    decimal NotaPrac1,
    decimal NotaPrac2,
    decimal NotaPrac3,
    decimal NotaPrac4,
    decimal PromedioPractica,
    decimal PonderadoPractica,
    // Nota de examen
    decimal NotaExamen,
    decimal PonderadoExamen,
    // Promedio general
    decimal PromGeneral,
    string? Observacion
);
