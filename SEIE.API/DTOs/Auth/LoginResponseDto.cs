namespace SEIE.API.DTOs.Auth;

public record LoginResponseDto(
    string Token,
    int IdUsuario,
    string NombreCompleto,
    int IdRol,
    string NombreRol,
    int IdFilial,
    DateTime Expiracion
);
