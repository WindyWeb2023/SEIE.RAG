namespace SEIE.API.DTOs.Reportes;

public record ReportePensionesDto(
    int IdAlumno,
    string NombreCompleto,
    string? CiAlum,
    string? Anio,
    string? Febrero,
    string? Marzo,
    string? Abril,
    string? Mayo,
    string? Junio,
    string? Julio,
    string? Agosto,
    string? Septiembre,
    string? Octubre,
    string? Noviembre,
    int Monto,
    int TotalAcumulado
);
