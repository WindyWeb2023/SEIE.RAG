namespace SEIE.API.DTOs.Docentes;

public record ActualizarDocenteDto(
    string NombreDoc,
    string ApellidoDoc,
    int IdFilial,
    string Ci,
    int Telefono,
    int IdGrado,
    string Login);
