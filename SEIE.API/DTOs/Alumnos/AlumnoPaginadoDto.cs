namespace SEIE.API.DTOs.Alumnos;

public record AlumnoPaginadoDto(
    List<AlumnoDto> Items,
    int TotalRegistros,
    int Pagina,
    int TamanoPagina);
