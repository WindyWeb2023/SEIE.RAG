using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// ── DTOs locales para Chatbot ──────────────────────────────────────────────

public record ConsultaChatbotDto(string Pregunta);

public record RespuestaChatbotDto(
    string Respuesta,
    List<string> Fuentes,
    bool InformacionEncontrada
);

public record ChatbotResultado(
    RespuestaChatbotDto? Respuesta,
    int StatusCode,
    string? Error
);

/// <summary>
/// Servicio para llamadas al endpoint del chatbot RAG de SEIE.API.
/// </summary>
public class ChatbotApiService
{
    private readonly HttpClient _http;

    public ChatbotApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ChatbotResultado> ConsultarAsync(string pregunta)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/chatbot/consulta", new ConsultaChatbotDto(pregunta));
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<RespuestaChatbotDto>();
                return new ChatbotResultado(result, (int)response.StatusCode, null);
            }
            return new ChatbotResultado(null, (int)response.StatusCode, null);
        }
        catch (Exception ex)
        {
            return new ChatbotResultado(null, 0, ex.Message);
        }
    }
}
