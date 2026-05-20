namespace SEIE.API.DTOs.Ventas;

public record ReporteVentasDto(
    IEnumerable<ReporteVentaItemDto> Ventas,
    int GranTotal
);

public record ReporteVentaItemDto(
    int IdVenta,
    string NombreAlumno,
    string NombreLibro,
    string Fecha,
    int Cantidad,
    int Total
);
