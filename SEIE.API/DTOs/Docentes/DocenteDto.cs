namespace SEIE.API.DTOs.Docentes;

public record DocenteDto(
    int IdDocente,
    string NombreDoc,
    string ApellidoDoc,
    string NombreFilial,
    string Ci,
    int Telefono,
    string NombreGrado,
    string Login);
