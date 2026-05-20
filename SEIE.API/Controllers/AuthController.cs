using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Auth;
using SEIE.API.Services;
using SEIE.API.Data;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly DataContext _db;

    public AuthController(IAuthService authService, DataContext db)
    {
        _authService = authService;
        _db = db;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet("debug/users")]
    public IActionResult DebugUsers()
    {
        var users = _db.Usuarios.ToList();
        return Ok(new { 
            totalUsers = users.Count,
            users = users.Select(u => new { 
                u.Login, 
                u.NombreUser, 
                u.ApellidoUser,
                u.IdRol,
                RoleName = u.IdRol switch {
                    1 => "Alumno",
                    2 => "Administrador", 
                    3 => "Secretaria",
                    4 => "Cajero",
                    5 => "Academico",
                    _ => "Desconocido"
                }
            })
        });
    }
}
