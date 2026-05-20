using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Cursos;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/cursos")]
public class CursosController : ControllerBase
{
    private readonly ICursosService _service;

    public CursosController(ICursosService service)
    {
        _service = service;
    }

    // GET /api/cursos
    // Any authenticated user can list courses
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET /api/cursos/{id}
    // Any authenticated user can view a course
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    // POST /api/cursos
    // Only Administrador or Secretaria
    [HttpPost]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> Create([FromBody] CrearCursoDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.IdAula }, result);
    }

    // PUT /api/cursos/{id}
    // Only Administrador or Secretaria
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> Update(int id, [FromBody] ActualizarCursoDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return Ok(result);
    }
}
