namespace SEIE.API.DTOs.Calificaciones;

public record CrearPracticaDto(
    int IdAlumno,
    string Aula,
    decimal NotaPrac1,
    decimal NotaPrac2,
    decimal NotaPrac3,
    decimal NotaPrac4
);
