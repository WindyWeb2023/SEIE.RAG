using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SEIE.API.Data;
using SEIE.API.DTOs.Auth;
using SEIE.API.Exceptions;

namespace SEIE.API.Services;

public class AuthService : IAuthService
{
    private readonly DataContext _db;
    private readonly IConfiguration _config;

    public AuthService(DataContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Login == dto.Login);

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
            throw new DomainException("Credenciales inválidas.", 401);

        var jwtSection = _config.GetSection("Jwt");
        var secretKey = jwtSection["SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey no configurada.");
        var issuer = jwtSection["Issuer"];
        var audience = jwtSection["Audience"];
        var expirationHours = jwtSection.GetValue<int>("ExpirationHours", 8);

        var expiracion = DateTime.UtcNow.AddHours(expirationHours);
        var nombreCompleto = $"{usuario.NombreUser} {usuario.ApellidoUser}".Trim();

        var claims = new[]
        {
            new Claim("idUsuario", usuario.IdUsuario.ToString()),
            new Claim("idRol", usuario.IdRol.ToString()),
            new Claim("idFilial", usuario.IdFilial.ToString()),
            new Claim("nombreCompleto", nombreCompleto),
            new Claim(ClaimTypes.Role, usuario.Rol?.NombreRol ?? string.Empty),
            new Claim(ClaimTypes.Name, nombreCompleto)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiracion,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginResponseDto(
            Token: tokenString,
            IdUsuario: usuario.IdUsuario,
            NombreCompleto: nombreCompleto,
            IdRol: usuario.IdRol,
            NombreRol: usuario.Rol?.NombreRol ?? string.Empty,
            IdFilial: usuario.IdFilial,
            Expiracion: expiracion
        );
    }
}
