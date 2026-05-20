namespace SEIE.API.DTOs.Calificaciones;

public record PracticaDto(
    int IdPractica,
    int IdAlumno,
    string NombreAlumno,
    string Aula,
    decimal NotaPrac1,
    decimal NotaPrac2,
    decimal NotaPrac3,
    decimal NotaPrac4,
    decimal Promedio,
    decimal Ponderado
);
