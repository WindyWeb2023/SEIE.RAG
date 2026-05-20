using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/reportes")]
public class ReportesController : ControllerBase
{
    private readonly IReportesService _service;

    public ReportesController(IReportesService service)
    {
        _service = service;
    }

    // GET /api/reportes/alumnos/filial/{filialId}
    // Accessible by Administrador or Secretaria
    [HttpGet("alumnos/filial/{filialId:int}")]
    [Authorize(Policy = "AdminOSecretaria")]
    public async Task<IActionResult> GetAlumnosPorFilial(int filialId)
    {
        var result = await _service.GetAlumnosPorFilialAsync(filialId);
        return Ok(result);
    }

    // GET /api/reportes/calificaciones/curso/{cursoId}
    // Accessible by Administrador or Académico
    [HttpGet("calificaciones/curso/{cursoId:int}")]
    [Authorize(Policy = "AdminOAcademico")]
    public async Task<IActionResult> GetCalificacionesPorCurso(int cursoId)
    {
        var result = await _service.GetCalificacionesPorCursoAsync(cursoId);
        return Ok(result);
    }

    // GET /api/reportes/asistencia/curso/{cursoId}
    // Accessible by Administrador or Académico
    [HttpGet("asistencia/curso/{cursoId:int}")]
    [Authorize(Policy = "AdminOAcademico")]
    public async Task<IActionResult> GetAsistenciaPorCurso(int cursoId)
    {
        var result = await _service.GetAsistenciaPorCursoAsync(cursoId);
        return Ok(result);
    }

    // GET /api/reportes/pensiones/anio/{anio}
    // Accessible by Administrador or Cajero
    [HttpGet("pensiones/anio/{anio}")]
    [Authorize(Policy = "AdminOCajero")]
    public async Task<IActionResult> GetPensionesPorAnio(string anio)
    {
        var result = await _service.GetPensionesPorAnioAsync(anio);
        return Ok(result);
    }

    // GET /api/reportes/ventas?fechaInicio=...&fechaFin=...
    // Accessible by Administrador or Cajero
    [HttpGet("ventas")]
    [Authorize(Policy = "AdminOCajero")]
    public async Task<IActionResult> GetVentas(
        [FromQuery] string? fechaInicio = null,
        [FromQuery] string? fechaFin = null)
    {
        var result = await _service.GetVentasAsync(fechaInicio, fechaFin);
        return Ok(result);
    }

    // GET /api/reportes/docentes
    // Accessible by Administrador only
    [HttpGet("docentes")]
    [Authorize(Policy = "Administrador")]
    public async Task<IActionResult> GetDocentes()
    {
        var result = await _service.GetDocentesAsync();
        return Ok(result);
    }
}
