using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SEIE.API.DTOs.Pensiones;
using SEIE.API.Exceptions;
using SEIE.API.Services;

namespace SEIE.API.Controllers;

[ApiController]
[Route("api/pensiones")]
public class PensionesController : ControllerBase
{
    private readonly IPensionesService _service;

    public PensionesController(IPensionesService service)
    {
        _service = service;
    }

    // POST /api/pensiones
    // Roles: Admin (3), Cajero (5)
    [HttpPost]
    [Authorize(Policy = "AdminOCajero")]
    public async Task<IActionResult> Create([FromBody] CrearPensionDto dto)
    {
        var result = await _service.CreatePensionAsync(dto);
        return CreatedAtAction(
            nameof(GetByAlumnoAnio),
            new { alumnoId = result.IdAlumno, anio = result.Anio },
            result);
    }

    // GET /api/pensiones/alumno/{alumnoId}/anio/{anio}
    // Roles: Admin (3), Cajero (5), Alumno (2) — Alumno solo puede ver sus propios datos
    [HttpGet("alumno/{alumnoId:int}/anio/{anio}")]
    [Authorize]
    public async Task<IActionResult> GetByAlumnoAnio(int alumnoId, string anio)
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

        var result = await _service.GetByAlumnoAnioAsync(alumnoId, anio);
        return Ok(result);
    }

    // PUT /api/pensiones/{id}/pagar
    // Roles: Admin (3), Cajero (5)
    [HttpPut("{id:int}/pagar")]
    [Authorize(Policy = "AdminOCajero")]
    public async Task<IActionResult> PagarMeses(int id, [FromBody] PagarMesesDto dto)
    {
        var result = await _service.PagarMesesAsync(id, dto);
        return Ok(result);
    }

    // GET /api/pensiones/{id}/comprobante
    // Roles: Admin (3), Cajero (5)
    [HttpGet("{id:int}/comprobante")]
    [Authorize(Policy = "AdminOCajero")]
    public async Task<IActionResult> GetComprobante(int id)
    {
        var pension = await _service.GetByIdAsync(id);

        var mesesCancelados = ObtenerMesesCancelados(pension);

        var pdfBytes = GenerarComprobantePdf(pension, mesesCancelados);

        return File(pdfBytes, "application/pdf",
            $"comprobante_pension_{pension.IdPension}.pdf");
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static List<string> ObtenerMesesCancelados(PensionDto pension)
    {
        var meses = new Dictionary<string, string>
        {
            { "Febrero", pension.Febrero },
            { "Marzo", pension.Marzo },
            { "Abril", pension.Abril },
            { "Mayo", pension.Mayo },
            { "Junio", pension.Junio },
            { "Julio", pension.Julio },
            { "Agosto", pension.Agosto },
            { "Septiembre", pension.Septiembre },
            { "Octubre", pension.Octubre },
            { "Noviembre", pension.Noviembre }
        };

        return meses
            .Where(kvp => kvp.Value == "Cancelado")
            .Select(kvp => kvp.Key)
            .ToList();
    }

    private static byte[] GenerarComprobantePdf(PensionDto pension, List<string> mesesCancelados)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header()
                    .Text("COMPROBANTE DE PAGO DE PENSIÓN")
                    .SemiBold()
                    .FontSize(16)
                    .AlignCenter();

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(col =>
                    {
                        col.Spacing(8);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Nombre:").SemiBold();
                            row.RelativeItem().Text(pension.NombreAlumno);
                        });

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Apellido:").SemiBold();
                            row.RelativeItem().Text(pension.ApellidoAlumno);
                        });

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Año:").SemiBold();
                            row.RelativeItem().Text(pension.Anio);
                        });

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Monto por mes:").SemiBold();
                            row.RelativeItem().Text($"Bs. {pension.Monto}");
                        });

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Total pagado:").SemiBold();
                            row.RelativeItem().Text($"Bs. {pension.Total}");
                        });

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Fecha:").SemiBold();
                            row.RelativeItem().Text(pension.Fecha);
                        });

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Usuario cajero:").SemiBold();
                            row.RelativeItem().Text(pension.Usuario);
                        });

                        col.Item().PaddingTop(8).Text("Meses cancelados:").SemiBold();

                        if (mesesCancelados.Count == 0)
                        {
                            col.Item().Text("Ningún mes cancelado.").Italic();
                        }
                        else
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(30);
                                    columns.RelativeColumn();
                                });

                                for (var i = 0; i < mesesCancelados.Count; i++)
                                {
                                    var idx = i + 1;
                                    var mes = mesesCancelados[i];
                                    table.Cell().Text($"{idx}.");
                                    table.Cell().Text(mes);
                                }
                            });
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Generado el: ");
                        text.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                    });
            });
        });

        return document.GeneratePdf();
    }
}
