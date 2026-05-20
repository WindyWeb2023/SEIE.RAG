using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Alumnos;
using SEIE.API.Exceptions;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/alumnos")]
public class AlumnosController : ControllerBase
{
    private readonly IAlumnosService _service;

    public AlumnosController(IAlumnosService service)
    {
        _service = service;
    }

    // GET /api/alumnos?pagina=1&tamanoPagina=50
    // Accessible by Administrador (idRol=3) or Secretaria (idRol=4)
    [HttpGet]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> GetPaginado(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 50)
    {
        var result = await _service.GetPaginadoAsync(pagina, tamanoPagina);
        return Ok(result);
    }

    // GET /api/alumnos/{id}
    // Accessible by Admin, Secretaria, or Alumno (own data only)
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        // Si es Alumno (idRol = 1), solo puede ver sus propios datos
        var idRolClaim = User.FindFirst("idRol")?.Value;
        if (idRolClaim == "1")
        {
            var idUsuarioClaim = User.FindFirst("idUsuario")?.Value;
            if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario != id)
                throw new DomainException("Acceso denegado.", 403);
        }

        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    // GET /api/alumnos/ci/{ci}
    // Accessible by Administrador or Secretaria
    [HttpGet("ci/{ci:int}")]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> GetByCi(int ci)
    {
        var result = await _service.GetByCiAsync(ci);
        return Ok(result);
    }

    // POST /api/alumnos
    // Accessible by Administrador or Secretaria
    [HttpPost]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> Create([FromBody] CrearAlumnoDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.IdAlumno }, result);
    }

    // PUT /api/alumnos/{id}
    // Accessible by Administrador or Secretaria
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> Update(int id, [FromBody] ActualizarAlumnoDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return Ok(result);
    }

    // DELETE /api/alumnos/{id}
    // Accessible by Administrador only
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
