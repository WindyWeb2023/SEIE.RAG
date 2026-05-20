namespace SEIE.API.DTOs.Reportes;

public record ReporteDocentesDto(
    int IdDocente,
    string NombreCompleto,
    string Ci,
    string Filial,
    string Grado,
    IList<string> CursosAsignados
);
