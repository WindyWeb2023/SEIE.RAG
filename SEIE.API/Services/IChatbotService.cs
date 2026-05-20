using SEIE.API.DTOs.Chatbot;

namespace SEIE.API.Services;

/// <summary>
/// Contexto del usuario autenticado que realiza la consulta al chatbot.
/// </summary>
public record ChatbotUserContext(
    int IdUsuario,
    int IdRol,
    int IdFilial,
    string NombreCompleto
);

public interface IChatbotService
{
    /// <summary>
    /// Procesa una consulta en lenguaje natural y retorna una respuesta generada por el LLM,
    /// filtrando el contexto académico según el rol del usuario.
    /// </summary>
    Task<RespuestaChatbotDto> ProcesarConsultaAsync(string pregunta, ChatbotUserContext contexto);

    /// <summary>
    /// Indexa un registro académico en el vector store para que esté disponible en futuras consultas RAG.
    /// </summary>
    /// <param name="tipo">Tipo de registro: "calificacion", "asistencia", "promgeneral", "pension"</param>
    /// <param name="idAlumno">Identificador del alumno al que pertenece el registro</param>
    /// <param name="idCurso">Identificador del curso (id_aula), o null si no aplica</param>
    /// <param name="contenido">Texto descriptivo del registro a indexar</param>
    Task IndexarRegistroAsync(string tipo, int idAlumno, int? idCurso, string contenido);
}
