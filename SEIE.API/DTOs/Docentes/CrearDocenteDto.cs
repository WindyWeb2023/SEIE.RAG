namespace SEIE.API.DTOs.Docentes;

public record CrearDocenteDto(
    string NombreDoc,
    string ApellidoDoc,
    int IdFilial,
    string Ci,
    int Telefono,
    int IdGrado,
    int IdRol,
    string Login,
    string Password);
