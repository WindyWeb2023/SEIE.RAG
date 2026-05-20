namespace SEIE.API.DTOs.Reportes;

public record ReporteVentaItemDto(
    int IdVenta,
    string NombreAlumno,
    string Libro,
    string? Fecha,
    int Cantidad,
    int Precio,
    int Total
);

public record ReporteVentasDto(
    IList<ReporteVentaItemDto> Items,
    int GranTotal
);
