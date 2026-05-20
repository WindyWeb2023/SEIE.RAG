namespace SEIE.API.DTOs.Reportes;

public record ReporteAlumnosDto(
    int IdAlumno,
    string NombreCompleto,
    int Ci,
    string Idioma,
    string Beca,
    string Curso
);
