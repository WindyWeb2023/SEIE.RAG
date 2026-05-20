using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Inscripciones;
using SEIE.API.Exceptions;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/inscripciones")]
public class InscripcionesController : ControllerBase
{
    private readonly IInscripcionesService _service;

    public InscripcionesController(IInscripcionesService service)
    {
        _service = service;
    }

    // POST /api/inscripciones
    // Accessible by Administrador (idRol=3) or Secretaria (idRol=4)
    [HttpPost]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> Create([FromBody] CrearInscripcionDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetByAlumno), new { alumnoId = result.IdAlumno }, result);
    }

    // GET /api/inscripciones/alumno/{alumnoId}
    // Accessible by Admin, Secretaria, or Alumno (own data only)
    [HttpGet("alumno/{alumnoId:int}")]
    [Authorize]
    public async Task<IActionResult> GetByAlumno(int alumnoId)
    {
        // Si es Alumno (idRol = 1), solo puede ver sus propias inscripciones
        var idRolClaim = User.FindFirst("idRol")?.Value;
        if (idRolClaim == "1")
        {
            var idUsuarioClaim = User.FindFirst("idUsuario")?.Value;
            if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario != alumnoId)
                throw new DomainException("Acceso denegado.", 403);
        }

        var result = await _service.GetByAlumnoAsync(alumnoId);
        return Ok(result);
    }

    // GET /api/inscripciones/curso/{cursoId}
    // Accessible by Admin, Secretaria, or Académico
    [HttpGet("curso/{cursoId:int}")]
    [Authorize(Policy = "AdminSecretariaOAcademico")]
    public async Task<IActionResult> GetByCurso(int cursoId)
    {
        var result = await _service.GetByCursoAsync(cursoId);
        return Ok(result);
    }
}
