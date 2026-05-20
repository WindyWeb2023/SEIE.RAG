namespace SEIE.API.DTOs.Pensiones;

public record CrearPensionDto(
    int IdAlumno,
    string CiAlum,
    string Fecha,
    string Anio,
    int MontoBase,
    string Usuario
);
