namespace SEIE.API.DTOs.Ventas;

public record CrearVentaDto(
    string UsuarioRegistra,
    int IdAlumno,
    int IdLibro,
    string Fecha,
    string Anio,
    int Precio,
    int Cantidad
);
