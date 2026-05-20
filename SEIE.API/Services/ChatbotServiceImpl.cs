using Microsoft.Extensions.Logging;
using SEIE.API.DTOs.Chatbot;

namespace SEIE.API.Services;

/// <summary>
/// Implementación mínima del servicio de chatbot. Esta implementación es un fallback
/// cuando la versión completa (Semantic Kernel) está deshabilitada en el código.
/// Provee respuestas por defecto y no realiza indexación real.
/// </summary>
public class ChatbotService : IChatbotService
{
    private readonly ILogger<ChatbotService> _logger;

    public ChatbotService(ILogger<ChatbotService> logger)
    {
        _logger = logger;
    }

    public Task<RespuestaChatbotDto> ProcesarConsultaAsync(string pregunta, ChatbotUserContext contexto)
    {
        _logger.LogInformation("Chatbot fallback invoked for pregunta: {Pregunta}", pregunta);

        var respuesta = "El servicio de chatbot no está disponible en este entorno. Intenta más tarde.";
        return Task.FromResult(new RespuestaChatbotDto(respuesta, new List<string>(), false));
    }

    public Task IndexarRegistroAsync(string tipo, int idAlumno, int? idCurso, string contenido)
    {
        _logger.LogDebug("IndexarRegistroAsync called (noop) tipo={Tipo} idAlumno={IdAlumno} idCurso={IdCurso}", tipo, idAlumno, idCurso);
        return Task.CompletedTask;
    }
}
