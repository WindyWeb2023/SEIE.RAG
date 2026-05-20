using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.Exceptions;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/promgeneral")]
public class PromGeneralController : ControllerBase
{
    private readonly ICalificacionesService _service;

    public PromGeneralController(ICalificacionesService service)
    {
        _service = service;
    }

    // GET /api/promgeneral/alumno/{alumnoId}/curso/{cursoId}
    // Roles: Admin (3), Académico (7), Docente (6), Alumno (2) — Alumno solo puede ver el suyo
    [HttpGet("alumno/{alumnoId:int}/curso/{cursoId:int}")]
    [Authorize]
    public async Task<IActionResult> GetByAlumnoYCurso(int alumnoId, int cursoId)
    {
        var idRolClaim = User.FindFirst("idRol")?.Value;

        // Validar roles permitidos: Admin (2), Académico (5), Alumno (1)
        if (idRolClaim is not ("1" or "2" or "5"))
            throw new DomainException("Acceso denegado.", 403);

        // Si es Alumno, solo puede ver su propio promedio
        if (idRolClaim == "1")
        {
            var idUsuarioClaim = User.FindFirst("idUsuario")?.Value;
            if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario != alumnoId)
                throw new DomainException("Acceso denegado.", 403);
        }

        var result = await _service.GetPromGeneralByAlumnoYCursoAsync(alumnoId, cursoId);
        if (result is null)
            return NotFound(new { mensaje = $"No se encontró promedio general para el alumno {alumnoId} en el curso {cursoId}." });

        return Ok(result);
    }

    // GET /api/promgeneral/curso/{cursoId}
    // Roles: Admin (3), Académico (7), Docente (6)
    // Ordenado por prom_general desc
    [HttpGet("curso/{cursoId:int}")]
    [Authorize(Policy = "AdminAcademicoODocente")]
    public async Task<IActionResult> GetByCurso(int cursoId)
    {
        var result = await _service.GetPromGeneralByCursoAsync(cursoId);
        return Ok(result);
    }
}
