namespace SEIE.API.DTOs.Ventas;

public record VentaDto(
    int IdVenta,
    string NombreAlumno,
    string NombreLibro,
    string Fecha,
    string Anio,
    int Precio,
    int Cantidad,
    int Total
);
