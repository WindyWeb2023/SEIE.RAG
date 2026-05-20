using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.DTOs.Catalogos;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/catalogos")]
[Authorize(Policy = "Administrador")]
public class CatalogosController : ControllerBase
{
    private readonly ICatalogosService _service;

    public CatalogosController(ICatalogosService service)
    {
        _service = service;
    }

    // ── Filiales ───────────────────────────────────────────────────────────

    [HttpGet("filiales")]
    public async Task<IActionResult> GetFiliales()
    {
        var result = await _service.GetAllFilialesAsync();
        return Ok(result);
    }

    [HttpGet("filiales/{id:int}")]
    public async Task<IActionResult> GetFilial(int id)
    {
        var result = await _service.GetFilialByIdAsync(id);
        return Ok(result);
    }

    [HttpPost("filiales")]
    public async Task<IActionResult> CreateFilial([FromBody] CrearFilialDto dto)
    {
        var result = await _service.CreateFilialAsync(dto);
        return CreatedAtAction(nameof(GetFilial), new { id = result.IdFilial }, result);
    }

    [HttpPut("filiales/{id:int}")]
    public async Task<IActionResult> UpdateFilial(int id, [FromBody] CrearFilialDto dto)
    {
        var result = await _service.UpdateFilialAsync(id, dto);
        return Ok(result);
    }

    // ── Idiomas ────────────────────────────────────────────────────────────

    [HttpGet("idiomas")]
    public async Task<IActionResult> GetIdiomas()
    {
        var result = await _service.GetAllIdiomasAsync();
        return Ok(result);
    }

    [HttpGet("idiomas/{id:int}")]
    public async Task<IActionResult> GetIdioma(int id)
    {
        var result = await _service.GetIdiomaByIdAsync(id);
        return Ok(result);
    }

    [HttpPost("idiomas")]
    public async Task<IActionResult> CreateIdioma([FromBody] CrearIdiomaDto dto)
    {
        var result = await _service.CreateIdiomaAsync(dto);
        return CreatedAtAction(nameof(GetIdioma), new { id = result.IdIdioma }, result);
    }

    [HttpPut("idiomas/{id:int}")]
    public async Task<IActionResult> UpdateIdioma(int id, [FromBody] CrearIdiomaDto dto)
    {
        var result = await _service.UpdateIdiomaAsync(id, dto);
        return Ok(result);
    }

    // ── Grados ─────────────────────────────────────────────────────────────

    [HttpGet("grados")]
    public async Task<IActionResult> GetGrados()
    {
        var result = await _service.GetAllGradosAsync();
        return Ok(result);
    }

    [HttpGet("grados/{id:int}")]
    public async Task<IActionResult> GetGrado(int id)
    {
        var result = await _service.GetGradoByIdAsync(id);
        return Ok(result);
    }

    [HttpPost("grados")]
    public async Task<IActionResult> CreateGrado([FromBody] CrearGradoDto dto)
    {
        var result = await _service.CreateGradoAsync(dto);
        return CreatedAtAction(nameof(GetGrado), new { id = result.IdGrado }, result);
    }

    [HttpPut("grados/{id:int}")]
    public async Task<IActionResult> UpdateGrado(int id, [FromBody] CrearGradoDto dto)
    {
        var result = await _service.UpdateGradoAsync(id, dto);
        return Ok(result);
    }

    // ── Becas ──────────────────────────────────────────────────────────────

    [HttpGet("becas")]
    public async Task<IActionResult> GetBecas()
    {
        var result = await _service.GetAllBecasAsync();
        return Ok(result);
    }

    [HttpGet("becas/{id:int}")]
    public async Task<IActionResult> GetBeca(int id)
    {
        var result = await _service.GetBecaByIdAsync(id);
        return Ok(result);
    }

    [HttpPost("becas")]
    public async Task<IActionResult> CreateBeca([FromBody] CrearBecaDto dto)
    {
        var result = await _service.CreateBecaAsync(dto);
        return CreatedAtAction(nameof(GetBeca), new { id = result.IdBeca }, result);
    }

    [HttpPut("becas/{id:int}")]
    public async Task<IActionResult> UpdateBeca(int id, [FromBody] CrearBecaDto dto)
    {
        var result = await _service.UpdateBecaAsync(id, dto);
        return Ok(result);
    }

    // ── Modulos ────────────────────────────────────────────────────────────

    [HttpGet("modulos")]
    public async Task<IActionResult> GetModulos()
    {
        var result = await _service.GetAllModulosAsync();
        return Ok(result);
    }

    [HttpGet("modulos/{id}")]
    public async Task<IActionResult> GetModulo(string id)
    {
        var result = await _service.GetModuloByIdAsync(id);
        return Ok(result);
    }

    [HttpPost("modulos")]
    public async Task<IActionResult> CreateModulo([FromBody] CrearModuloDto dto)
    {
        var result = await _service.CreateModuloAsync(dto);
        return CreatedAtAction(nameof(GetModulo), new { id = result.IdModulo }, result);
    }

    [HttpPut("modulos/{id}")]
    public async Task<IActionResult> UpdateModulo(string id, [FromBody] CrearModuloDto dto)
    {
        var result = await _service.UpdateModuloAsync(id, dto);
        return Ok(result);
    }

    // ── Horarios ───────────────────────────────────────────────────────────

    [HttpGet("horarios")]
    public async Task<IActionResult> GetHorarios()
    {
        var result = await _service.GetAllHorariosAsync();
        return Ok(result);
    }

    [HttpGet("horarios/{id:int}")]
    public async Task<IActionResult> GetHorario(int id)
    {
        var result = await _service.GetHorarioByIdAsync(id);
        return Ok(result);
    }

    [HttpPost("horarios")]
    public async Task<IActionResult> CreateHorario([FromBody] CrearHorarioDto dto)
    {
        var result = await _service.CreateHorarioAsync(dto);
        return CreatedAtAction(nameof(GetHorario), new { id = result.IdHorario }, result);
    }

    [HttpPut("horarios/{id:int}")]
    public async Task<IActionResult> UpdateHorario(int id, [FromBody] CrearHorarioDto dto)
    {
        var result = await _service.UpdateHorarioAsync(id, dto);
        return Ok(result);
    }

    // ── Libros ─────────────────────────────────────────────────────────────

    [HttpGet("libros")]
    public async Task<IActionResult> GetLibros()
    {
        var result = await _service.GetAllLibrosAsync();
        return Ok(result);
    }

    [HttpGet("libros/{id:int}")]
    public async Task<IActionResult> GetLibro(int id)
    {
        var result = await _service.GetLibroByIdAsync(id);
        return Ok(result);
    }

    [HttpPost("libros")]
    public async Task<IActionResult> CreateLibro([FromBody] CrearLibroDto dto)
    {
        var result = await _service.CreateLibroAsync(dto);
        return CreatedAtAction(nameof(GetLibro), new { id = result.IdLibro }, result);
    }

    [HttpPut("libros/{id:int}")]
    public async Task<IActionResult> UpdateLibro(int id, [FromBody] CrearLibroDto dto)
    {
        var result = await _service.UpdateLibroAsync(id, dto);
        return Ok(result);
    }
}
