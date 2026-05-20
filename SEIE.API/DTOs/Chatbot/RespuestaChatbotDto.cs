namespace SEIE.API.DTOs.Chatbot;

public record RespuestaChatbotDto(
    string Respuesta,
    List<string> Fuentes,
    bool InformacionEncontrada
);
