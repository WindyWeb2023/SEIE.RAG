namespace SEIE.API.DTOs.Calificaciones;

public record CrearExamenDto(
    int IdDocente,
    string Fecha,
    string Aula,
    int IdAlumno,
    decimal NotaLibro
);
