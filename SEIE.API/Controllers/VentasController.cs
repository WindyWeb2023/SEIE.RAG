using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Ventas;
using SEIE.API.Exceptions;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/ventas")]
public class VentasController : ControllerBase
{
    private readonly IVentasService _service;

    public VentasController(IVentasService service)
    {
        _service = service;
    }

    // POST /api/ventas
    // Roles: Admin (3), Cajero (5)
    [HttpPost]
    [Authorize(Policy = "AdminOCajero")]
    public async Task<IActionResult> Create([FromBody] CrearVentaDto dto)
    {
        var result = await _service.CreateVentaAsync(dto);
        return CreatedAtAction(nameof(GetByAlumno), new { alumnoId = dto.IdAlumno }, result);
    }

    // GET /api/ventas/alumno/{alumnoId}
    // Roles: Admin (3), Cajero (5), Alumno (2) — Alumno solo puede ver sus propios datos
    [HttpGet("alumno/{alumnoId:int}")]
    [Authorize]
    public async Task<IActionResult> GetByAlumno(int alumnoId)
    {
        var idRolClaim = User.FindFirst("idRol")?.Value;

        // Validar roles permitidos: Admin (2), Cajero (4), Alumno (1)
        if (idRolClaim is not ("1" or "2" or "4"))
            throw new DomainException("Acceso denegado.", 403);

        // Si es Alumno, solo puede ver sus propios datos
        if (idRolClaim == "1")
        {
            var idUsuarioClaim = User.FindFirst("idUsuario")?.Value;
            if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario != alumnoId)
                throw new DomainException("Acceso denegado.", 403);
        }

        var result = await _service.GetByAlumnoAsync(alumnoId);
        return Ok(result);
    }

    // GET /api/ventas/reporte?fechaInicio=...&fechaFin=...
    // Roles: Admin (3), Cajero (5)
    [HttpGet("reporte")]
    [Authorize(Policy = "AdminOCajero")]
    public async Task<IActionResult> GetReporte(
        [FromQuery] string? fechaInicio,
        [FromQuery] string? fechaFin)
    {
        var result = await _service.GetReporteAsync(fechaInicio, fechaFin);
        return Ok(result);
    }
}
