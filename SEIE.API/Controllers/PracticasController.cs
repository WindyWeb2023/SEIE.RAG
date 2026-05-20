using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Calificaciones;
using SEIE.API.Exceptions;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/practicas")]
public class PracticasController : ControllerBase
{
    private readonly ICalificacionesService _service;

    public PracticasController(ICalificacionesService service)
    {
        _service = service;
    }

    // POST /api/practicas
    // Roles: Admin (3), Académico (7), Docente (6)
    [HttpPost]
    [Authorize(Policy = "AdminAcademicoODocente")]
    public async Task<IActionResult> Create([FromBody] CrearPracticaDto dto)
    {
        var result = await _service.CreatePracticaAsync(dto);
        return CreatedAtAction(
            nameof(GetByAlumnoYCurso),
            new { alumnoId = result.IdAlumno, cursoId = result.Aula },
            result);
    }

    // PUT /api/practicas/{id}
    // Roles: Admin (3), Académico (7), Docente (6)
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminAcademicoODocente")]
    public async Task<IActionResult> Update(int id, [FromBody] ActualizarPracticaDto dto)
    {
        var result = await _service.UpdatePracticaAsync(id, dto);
        return Ok(result);
    }

    // GET /api/practicas/alumno/{alumnoId}/curso/{cursoId}
    // cursoId es el id_aula del Curso
    // Roles: Admin (3), Académico (7), Docente (6), Alumno (2) — Alumno solo puede ver sus propias prácticas
    [HttpGet("alumno/{alumnoId:int}/curso/{cursoId:int}")]
    [Authorize]
    public async Task<IActionResult> GetByAlumnoYCurso(int alumnoId, int cursoId)
    {
        var idRolClaim = User.FindFirst("idRol")?.Value;

        // Validar roles permitidos: Admin (2), Académico (5), Alumno (1)
        if (idRolClaim is not ("1" or "2" or "5"))
            throw new DomainException("Acceso denegado.", 403);

        // Si es Alumno, solo puede ver sus propias prácticas
        if (idRolClaim == "1")
        {
            var idUsuarioClaim = User.FindFirst("idUsuario")?.Value;
            if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario != alumnoId)
                throw new DomainException("Acceso denegado.", 403);
        }

        var result = await _service.GetPracticasByAlumnoYCursoAsync(alumnoId, cursoId);
        return Ok(result);
    }
}
