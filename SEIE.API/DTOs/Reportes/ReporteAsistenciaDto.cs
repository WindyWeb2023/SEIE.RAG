namespace SEIE.API.DTOs.Reportes;

public record ReporteAsistenciaDto(
    int IdAlumno,
    string NombreCompleto,
    string Aula,
    string? Clase1,
    string? Clase2,
    string? Clase3,
    string? Clase4,
    string? Clase5,
    string? Clase6,
    string? Clase7,
    string? Clase8,
    string? Clase9,
    string? Clase10,
    string? Clase11,
    string? Clase12,
    string? Clase13,
    string? Clase14,
    string? Clase15,
    decimal PorcentajeAsistencia
);
