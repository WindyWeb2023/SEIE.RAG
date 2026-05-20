namespace SEIE.API.DTOs.Pensiones;

public record PensionDto(
    int IdPension,
    int IdAlumno,
    string NombreAlumno,
    string ApellidoAlumno,
    string Anio,
    string Febrero,
    string Marzo,
    string Abril,
    string Mayo,
    string Junio,
    string Julio,
    string Agosto,
    string Septiembre,
    string Octubre,
    string Noviembre,
    int Monto,
    int Cantidad,
    int Total,
    string Usuario,
    string Fecha
);
