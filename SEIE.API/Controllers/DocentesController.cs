using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Docentes;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/docentes")]
public class DocentesController : ControllerBase
{
    private readonly IDocentesService _service;

    public DocentesController(IDocentesService service)
    {
        _service = service;
    }

    // GET /api/docentes
    [HttpGet]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET /api/docentes/{id}
    [HttpGet("{id:int}")]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    // POST /api/docentes
    [HttpPost]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> Create([FromBody] CrearDocenteDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.IdDocente }, result);
    }

    // PUT /api/docentes/{id}
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> Update(int id, [FromBody] ActualizarDocenteDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return Ok(result);
    }
}
