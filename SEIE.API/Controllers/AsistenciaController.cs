using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Asistencia;
using SEIE.API.Exceptions;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/asistencia")]
public class AsistenciaController : ControllerBase
{
    private readonly IAsistenciaService _service;

    public AsistenciaController(IAsistenciaService service)
    {
        _service = service;
    }

    // POST /api/asistencia
    // Roles: Admin (3), Académico (7), Docente (1)
    [HttpPost]
    [Authorize(Policy = "AdminAcademicoODocente")]
    public async Task<IActionResult> Create([FromBody] CrearAsistenciaDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(
            nameof(GetByAlumnoYCurso),
            new { alumnoId = result.IdAlumno, cursoId = 0 },
            result);
    }

    // PUT /api/asistencia/{id}
    // Roles: Admin (3), Académico (7), Docente (1)
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminAcademicoODocente")]
    public async Task<IActionResult> Update(int id, [FromBody] ActualizarAsistenciaDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return Ok(result);
    }

    // GET /api/asistencia/alumno/{alumnoId}/curso/{cursoId}
    // Roles: Admin (3), Académico (7), Docente (1), Alumno (2) — Alumno solo puede ver su propia asistencia
    [HttpGet("alumno/{alumnoId:int}/curso/{cursoId:int}")]
    [Authorize]
    public async Task<IActionResult> GetByAlumnoYCurso(int alumnoId, int cursoId)
    {
        var idRolClaim = User.FindFirst("idRol")?.Value;

        // Validar roles permitidos: Admin (2), Académico (5), Alumno (1)
        if (idRolClaim is not ("1" or "2" or "5"))
            throw new DomainException("Acceso denegado.", 403);

        // Si es Alumno, solo puede ver su propia asistencia
        if (idRolClaim == "1")
        {
            var idUsuarioClaim = User.FindFirst("idUsuario")?.Value;
            if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario != alumnoId)
                throw new DomainException("Acceso denegado.", 403);
        }

        var result = await _service.GetByAlumnoYCursoAsync(alumnoId, cursoId);
        return Ok(result);
    }

    // GET /api/asistencia/curso/{cursoId}
    // Roles: Admin (3), Académico (7), Docente (1)
    // Retorna asistencias ordenadas de mayor a menor porcentaje
    [HttpGet("curso/{cursoId:int}")]
    [Authorize(Policy = "AdminAcademicoODocente")]
    public async Task<IActionResult> GetByCurso(int cursoId)
    {
        var result = await _service.GetByCursoAsync(cursoId);
        return Ok(result);
    }
}
