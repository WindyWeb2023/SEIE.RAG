using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Pensiones ────────────────────────────────────────────

public record PensionDto(
    int IdPension,
    int IdAlumno,
    string NombreAlumno,
    string ApellidoAlumno,
    string Anio,
    string Febrero,
    string Marzo,
    string Abril,
    string Mayo,
    string Junio,
    string Julio,
    string Agosto,
    string Septiembre,
    string Octubre,
    string Noviembre,
    int Monto,
    int Cantidad,
    int Total,
    string Usuario,
    string Fecha
);

public record CrearPensionDto(
    int IdAlumno,
    string CiAlum,
    string Fecha,
    string Anio,
    int MontoBase,
    string Usuario
);

public record PagarMesesDto(List<string> Meses);

/// <summary>
/// Servicio para llamadas al endpoint de pensiones de SEIE.API.
/// </summary>
public class PensionesApiService
{
    private readonly HttpClient _http;

    public PensionesApiService(HttpClient http)
    {
        _http = http;
    }

    /// <summary>Crea una pensión. Retorna HttpResponseMessage para que el caller maneje 409, etc.</summary>
    public async Task<HttpResponseMessage> CrearAsync(CrearPensionDto dto)
    {
        return await _http.PostAsJsonAsync("api/pensiones", dto);
    }

    /// <summary>Obtiene la pensión de un alumno por año. Retorna null si no existe (404).</summary>
    public async Task<PensionDto?> GetByAlumnoAnioAsync(int alumnoId, string anio)
    {
        var response = await _http.GetAsync($"api/pensiones/alumno/{alumnoId}/anio/{anio}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PensionDto>();
    }

    /// <summary>Marca meses como cancelados. Retorna HttpResponseMessage para que el caller maneje 409, etc.</summary>
    public async Task<HttpResponseMessage> PagarMesesAsync(int id, PagarMesesDto dto)
    {
        return await _http.PutAsJsonAsync($"api/pensiones/{id}/pagar", dto);
    }

    /// <summary>Descarga el comprobante PDF. Retorna los bytes del PDF.</summary>
    public async Task<byte[]?> GetComprobanteAsync(int id)
    {
        var response = await _http.GetAsync($"api/pensiones/{id}/comprobante");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }
}
