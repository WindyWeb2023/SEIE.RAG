using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Ventas ───────────────────────────────────────────────

public record VentaDto(
    int IdVenta,
    string NombreAlumno,
    string NombreLibro,
    string Fecha,
    string Anio,
    int Precio,
    int Cantidad,
    int Total
);

public record CrearVentaDto(
    string UsuarioRegistra,
    int IdAlumno,
    int IdLibro,
    string Fecha,
    string Anio,
    int Precio,
    int Cantidad
);

public record ReporteVentasDto(
    List<VentaDto> Ventas,
    int GranTotal
);

/// <summary>
/// Servicio para llamadas al endpoint de ventas de SEIE.API.
/// </summary>
public class VentasApiService
{
    private readonly HttpClient _http;

    public VentasApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<VentaDto?> CrearAsync(CrearVentaDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/ventas", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<VentaDto>();
    }

    public async Task<List<VentaDto>?> GetByAlumnoAsync(int alumnoId)
    {
        return await _http.GetFromJsonAsync<List<VentaDto>>($"api/ventas/alumno/{alumnoId}");
    }

    public async Task<ReporteVentasDto?> GetReporteAsync(string fechaInicio, string fechaFin)
    {
        return await _http.GetFromJsonAsync<ReporteVentasDto>(
            $"api/ventas/reporte?fechaInicio={fechaInicio}&fechaFin={fechaFin}");
    }
}
