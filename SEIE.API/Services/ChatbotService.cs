//using Microsoft.EntityFrameworkCore;
//using Microsoft.SemanticKernel;
//using Microsoft.SemanticKernel.ChatCompletion;
//using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
//using Microsoft.SemanticKernel.Connectors.Ollama;
//using Microsoft.SemanticKernel.Connectors.Qdrant;
//using Microsoft.SemanticKernel.Embeddings;
//using Microsoft.SemanticKernel.Memory;
//using SEIE.API.Data;
//using SEIE.API.DTOs.Chatbot;

//#pragma warning disable SKEXP0001, SKEXP0010, SKEXP0020, SKEXP0050, SKEXP0070, SKEXP0080

//namespace SEIE.API.Services;

///// <summary>
///// Implementación del chatbot RAG con Semantic Kernel.
///// Soporta AzureOpenAI y Ollama como proveedores de LLM (configurable en appsettings.json).
///// El vector store usa Qdrant para almacenar y recuperar embeddings académicos.
///// </summary>
//public class ChatbotService : IChatbotService
//{
//    // Nombre de la colección en Qdrant
//    private const string CollectionName = "seie_academico";

//    // Dimensión de embeddings para text-embedding-ada-002 (AzureOpenAI) y nomic-embed-text (Ollama)
//    private const int EmbeddingDimension = 1536;

//    private readonly IConfiguration _config;
//    private readonly DataContext _db;
//    private readonly ILogger<ChatbotService> _logger;

//    public ChatbotService(
//        IConfiguration config,
//        DataContext db,
//        ILogger<ChatbotService> logger)
//    {
//        _config = config;
//        _db = db;
//        _logger = logger;
//    }

//    // ── Consulta RAG ───────────────────────────────────────────────────────

//    public async Task<RespuestaChatbotDto> ProcesarConsultaAsync(
//        string pregunta,
//        ChatbotUserContext contexto)
//    {
//        try
//        {
//            // 1. Obtener datos estructurados de la BD según el rol
//            var datosEstructurados = await ObtenerDatosEstructuradosAsync(contexto);

//            // 2. Intentar recuperar contexto semántico del vector store
//            var fragmentosSemanticos = await BuscarEnVectorStoreAsync(pregunta, contexto);

//            // 3. Construir el contexto combinado
//            var contextoCompleto = CombinarContexto(datosEstructurados, fragmentosSemanticos);

//            if (string.IsNullOrWhiteSpace(contextoCompleto))
//            {
//                return new RespuestaChatbotDto(
//                    "No encontré información relevante para responder tu consulta.",
//                    [],
//                    false
//                );
//            }

//            // 4. Generar respuesta con el LLM
//            var respuesta = await GenerarRespuestaAsync(pregunta, contextoCompleto, contexto);

//            var fuentes = fragmentosSemanticos
//                .Select(f => f.Metadata.Id)
//                .Distinct()
//                .ToList();

//            return new RespuestaChatbotDto(respuesta, fuentes, true);
//        }
//        catch (HttpRequestException ex) when (IsLlmUnavailable(ex))
//        {
//            _logger.LogWarning(ex, "LLM no disponible al procesar consulta del chatbot.");
//            throw new LlmUnavailableException("El servicio de inteligencia artificial no está disponible en este momento. Por favor, intenta más tarde.");
//        }
//        catch (TaskCanceledException ex)
//        {
//            _logger.LogWarning(ex, "Timeout al conectar con el LLM.");
//            throw new LlmUnavailableException("La consulta tardó demasiado. Por favor, intenta más tarde.");
//        }
//        catch (LlmUnavailableException)
//        {
//            throw;
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Error inesperado al procesar consulta del chatbot.");
//            throw new LlmUnavailableException("Ocurrió un error al procesar tu consulta. Por favor, intenta más tarde.");
//        }
//    }

//    // ── Indexación ─────────────────────────────────────────────────────────

//    public async Task IndexarRegistroAsync(
//        string tipo,
//        int idAlumno,
//        int? idCurso,
//        string contenido)
//    {
//        try
//        {
//            var memory = await BuildSemanticMemoryAsync();
//            if (memory is null)
//            {
//                _logger.LogWarning("No se pudo construir el vector store. Indexación omitida.");
//                return;
//            }

//            var id = idCurso.HasValue
//                ? $"{tipo}_{idAlumno}_{idCurso}"
//                : $"{tipo}_{idAlumno}";

//            // Metadatos adicionales para filtrado por rol
//            var descripcion = $"alumno:{idAlumno} curso:{idCurso?.ToString() ?? "N/A"} tipo:{tipo}";

//            await memory.SaveInformationAsync(
//                collection: CollectionName,
//                text: contenido,
//                id: id,
//                description: descripcion,
//                additionalMetadata: $"idAlumno={idAlumno};idCurso={idCurso?.ToString() ?? ""}");
//        }
//        catch (Exception ex)
//        {
//            // La indexación no debe interrumpir el flujo principal
//            _logger.LogWarning(ex, "Error al indexar registro {Tipo} para alumno {IdAlumno}.", tipo, idAlumno);
//        }
//    }

//    // ── Datos estructurados de la BD ───────────────────────────────────────

//    private async Task<string> ObtenerDatosEstructuradosAsync(ChatbotUserContext contexto)
//    {
//        var sb = new System.Text.StringBuilder();

//        // Rol 2 = Alumno: solo sus propios datos
//        if (contexto.IdRol == 2)
//        {
//            await AgregarDatosAlumnoAsync(sb, contexto.IdUsuario);
//        }
//        // Rol 7 = Académico, Rol 1 = Docente: datos de sus cursos
//        else if (contexto.IdRol is 7 or 1)
//        {
//            await AgregarDatosDocenteAsync(sb, contexto.IdUsuario);
//        }
//        // Rol 3 = Admin, Rol 5 = Cajero, Rol 4 = Secretaria: acceso completo
//        else
//        {
//            await AgregarDatosCompletosAsync(sb);
//        }

//        return sb.ToString();
//    }

//    private async Task AgregarDatosAlumnoAsync(System.Text.StringBuilder sb, int idAlumno)
//    {
//        // Calificaciones
//        var practicas = await _db.Practicas
//            .AsNoTracking()
//            .Where(p => p.IdAlumno == idAlumno)
//            .ToListAsync();

//        if (practicas.Any())
//        {
//            sb.AppendLine("=== PRÁCTICAS ===");
//            foreach (var p in practicas)
//                sb.AppendLine($"Curso (aula): {p.Aula} | Notas: {p.NotaPrac1}, {p.NotaPrac2}, {p.NotaPrac3}, {p.NotaPrac4} | Promedio: {p.Promedio} | Ponderado: {p.Ponderado}");
//        }

//        var examenes = await _db.Examenes
//            .AsNoTracking()
//            .Where(e => e.IdAlumno == idAlumno)
//            .ToListAsync();

//        if (examenes.Any())
//        {
//            sb.AppendLine("=== EXÁMENES ===");
//            foreach (var e in examenes)
//                sb.AppendLine($"Curso (aula): {e.Aula} | Nota libro: {e.NotaLibro} | Ponderado: {e.Ponderado} | Observación: {e.Observacion}");
//        }

//        var promedios = await _db.PromediosGenerales
//            .AsNoTracking()
//            .Where(pg => pg.IdAlumno == idAlumno)
//            .ToListAsync();

//        if (promedios.Any())
//        {
//            sb.AppendLine("=== PROMEDIOS GENERALES ===");
//            foreach (var pg in promedios)
//                sb.AppendLine($"Prom. práctica: {pg.PromPrac} | Prom. examen: {pg.PromExa} | Prom. general: {pg.PromGeneralVal} | Observación: {pg.Observacion}");
//        }

//        // Asistencia
//        var asistencias = await _db.Asistencias
//            .AsNoTracking()
//            .Where(a => a.IdAlumno == idAlumno)
//            .ToListAsync();

//        if (asistencias.Any())
//        {
//            sb.AppendLine("=== ASISTENCIA ===");
//            foreach (var a in asistencias)
//            {
//                var clases = new[] { a.Clase1, a.Clase2, a.Clase3, a.Clase4, a.Clase5,
//                    a.Clase6, a.Clase7, a.Clase8, a.Clase9, a.Clase10,
//                    a.Clase11, a.Clase12, a.Clase13, a.Clase14, a.Clase15 };
//                var presentes = clases.Count(c => string.Equals(c, "Presente", StringComparison.OrdinalIgnoreCase));
//                var porcentaje = Math.Round((decimal)presentes / 15 * 100, 2);
//                sb.AppendLine($"Aula: {a.Aula} | Presentes: {presentes}/15 | Porcentaje: {porcentaje}%");
//            }
//        }

//        // Pensiones
//        var pensiones = await _db.Pensiones
//            .AsNoTracking()
//            .Where(p => p.IdAlumno == idAlumno)
//            .ToListAsync();

//        if (pensiones.Any())
//        {
//            sb.AppendLine("=== PENSIONES ===");
//            foreach (var p in pensiones)
//                sb.AppendLine($"Año: {p.Anio} | Monto: {p.Monto} | Cancelados: {p.Cantidad} meses | Total pagado: {p.Total}");
//        }
//    }

//    private async Task AgregarDatosDocenteAsync(System.Text.StringBuilder sb, int idDocente)
//    {
//        // Obtener cursos del docente
//        var cursos = await _db.Cursos
//            .AsNoTracking()
//            .Where(c => c.IdDocente == idDocente)
//            .ToListAsync();

//        if (!cursos.Any())
//        {
//            sb.AppendLine("No se encontraron cursos asignados a este docente.");
//            return;
//        }

//        var aulaIds = cursos.Select(c => c.IdAula.ToString()).ToList();

//        sb.AppendLine("=== CURSOS ASIGNADOS ===");
//        foreach (var c in cursos)
//            sb.AppendLine($"Curso: {c.NombreCurso} | Aula: {c.Aula} | Fechas: {c.FechaIni} - {c.FechaFin}");

//        // Prácticas de alumnos en sus cursos
//        var practicas = await _db.Practicas
//            .Include(p => p.Alumno)
//            .AsNoTracking()
//            .Where(p => aulaIds.Contains(p.Aula))
//            .ToListAsync();

//        if (practicas.Any())
//        {
//            sb.AppendLine("=== PRÁCTICAS DE ALUMNOS ===");
//            foreach (var p in practicas)
//            {
//                var nombre = p.Alumno is not null ? $"{p.Alumno.NombreAlum} {p.Alumno.ApellidoAlumn}" : $"Alumno {p.IdAlumno}";
//                sb.AppendLine($"Alumno: {nombre} | Aula: {p.Aula} | Promedio: {p.Promedio} | Ponderado: {p.Ponderado}");
//            }
//        }

//        // Exámenes de alumnos en sus cursos
//        var examenes = await _db.Examenes
//            .Include(e => e.Alumno)
//            .AsNoTracking()
//            .Where(e => aulaIds.Contains(e.Aula))
//            .ToListAsync();

//        if (examenes.Any())
//        {
//            sb.AppendLine("=== EXÁMENES DE ALUMNOS ===");
//            foreach (var e in examenes)
//            {
//                var nombre = e.Alumno is not null ? $"{e.Alumno.NombreAlum} {e.Alumno.ApellidoAlumn}" : $"Alumno {e.IdAlumno}";
//                sb.AppendLine($"Alumno: {nombre} | Aula: {e.Aula} | Nota: {e.NotaLibro} | Ponderado: {e.Ponderado} | Observación: {e.Observacion}");
//            }
//        }

//        // Promedios generales
//        var promedios = await _db.PromediosGenerales
//            .Include(pg => pg.Alumno)
//            .AsNoTracking()
//            .Where(pg => pg.Alumno != null)
//            .ToListAsync();

//        // Filtrar por alumnos inscritos en los cursos del docente
//        var alumnosEnCursos = await _db.CurAlums
//            .AsNoTracking()
//            .Where(ca => cursos.Select(c => c.IdAula).Contains(ca.IdAula))
//            .Select(ca => ca.IdAlumno)
//            .Distinct()
//            .ToListAsync();

//        var promediosFiltrados = promedios.Where(pg => alumnosEnCursos.Contains(pg.IdAlumno)).ToList();

//        if (promediosFiltrados.Any())
//        {
//            sb.AppendLine("=== PROMEDIOS GENERALES ===");
//            foreach (var pg in promediosFiltrados)
//            {
//                var nombre = pg.Alumno is not null ? $"{pg.Alumno.NombreAlum} {pg.Alumno.ApellidoAlumn}" : $"Alumno {pg.IdAlumno}";
//                sb.AppendLine($"Alumno: {nombre} | Prom. general: {pg.PromGeneralVal} | Observación: {pg.Observacion}");
//            }
//        }
//    }

//    private async Task AgregarDatosCompletosAsync(System.Text.StringBuilder sb)
//    {
//        // Resumen de alumnos
//        var totalAlumnos = await _db.Alumnos.CountAsync();
//        sb.AppendLine($"=== RESUMEN GENERAL ===");
//        sb.AppendLine($"Total alumnos registrados: {totalAlumnos}");

//        // Promedios generales recientes (últimos 50)
//        var promedios = await _db.PromediosGenerales
//            .Include(pg => pg.Alumno)
//            .AsNoTracking()
//            .OrderByDescending(pg => pg.IdPromGeneral)
//            .Take(50)
//            .ToListAsync();

//        if (promedios.Any())
//        {
//            sb.AppendLine("=== PROMEDIOS GENERALES RECIENTES ===");
//            foreach (var pg in promedios)
//            {
//                var nombre = pg.Alumno is not null ? $"{pg.Alumno.NombreAlum} {pg.Alumno.ApellidoAlumn}" : $"Alumno {pg.IdAlumno}";
//                sb.AppendLine($"Alumno: {nombre} | Prom. general: {pg.PromGeneralVal} | Observación: {pg.Observacion}");
//            }
//        }

//        // Pensiones con meses pendientes
//        var pensionesConDeuda = await _db.Pensiones
//            .Include(p => p.Alumno)
//            .AsNoTracking()
//            .Where(p => p.Cantidad < 10)
//            .OrderByDescending(p => p.IdPension)
//            .Take(30)
//            .ToListAsync();

//        if (pensionesConDeuda.Any())
//        {
//            sb.AppendLine("=== PENSIONES CON MESES PENDIENTES ===");
//            foreach (var p in pensionesConDeuda)
//            {
//                var nombre = p.Alumno is not null ? $"{p.Alumno.NombreAlum} {p.Alumno.ApellidoAlumn}" : $"Alumno {p.IdAlumno}";
//                sb.AppendLine($"Alumno: {nombre} | Año: {p.Anio} | Cancelados: {p.Cantidad}/10 | Total pagado: {p.Total}");
//            }
//        }
//    }

//    // ── Búsqueda semántica en vector store ─────────────────────────────────

//    private async Task<List<MemoryQueryResult>> BuscarEnVectorStoreAsync(
//        string pregunta,
//        ChatbotUserContext contexto)
//    {
//        try
//        {
//            var memory = await BuildSemanticMemoryAsync();
//            if (memory is null)
//                return [];

//            var resultados = new List<MemoryQueryResult>();

//            await foreach (var resultado in memory.SearchAsync(
//                collection: CollectionName,
//                query: pregunta,
//                limit: 5,
//                minRelevanceScore: 0.6))
//            {
//                // Filtrar por rol: Alumno solo ve sus propios registros
//                if (contexto.IdRol == 2)
//                {
//                    var meta = resultado.Metadata.AdditionalMetadata ?? string.Empty;
//                    if (!meta.Contains($"idAlumno={contexto.IdUsuario}"))
//                        continue;
//                }
//                // Docente/Académico: filtrado ya aplicado en datos estructurados
//                // Admin/Cajero: sin restricciones

//                resultados.Add(resultado);
//            }

//            return resultados;
//        }
//        catch (Exception ex)
//        {
//            _logger.LogWarning(ex, "Error al buscar en vector store. Se continuará sin contexto semántico.");
//            return [];
//        }
//    }

//    // ── Generación de respuesta con LLM ────────────────────────────────────

//    private async Task<string> GenerarRespuestaAsync(
//        string pregunta,
//        string contexto,
//        ChatbotUserContext usuarioContexto)
//    {
//        var kernel = BuildKernel();
//        var chatService = kernel.GetRequiredService<IChatCompletionService>();

//        var instruccionesSistema = $"""
//            Eres un asistente académico del sistema SEIE (Sistema de Seguimiento e Información Estudiantil).
//            Tu función es responder preguntas sobre el rendimiento académico de los alumnos basándote ÚNICAMENTE
//            en la información proporcionada en el contexto.

//            REGLAS ESTRICTAS:
//            1. NUNCA inventes datos, calificaciones, nombres o cualquier información que no esté en el contexto.
//            2. Si la información solicitada no está en el contexto, responde: "No tengo información disponible sobre eso."
//            3. Responde siempre en español, de forma clara y concisa.
//            4. No reveles información de otros alumnos si el usuario es un alumno.
//            5. El usuario actual es: {usuarioContexto.NombreCompleto} (Rol ID: {usuarioContexto.IdRol}).

//            CONTEXTO ACADÉMICO DISPONIBLE:
//            {contexto}
//            """;

//        var historial = new ChatHistory(instruccionesSistema);
//        historial.AddUserMessage(pregunta);

//        var resultado = await chatService.GetChatMessageContentAsync(historial);
//        return resultado.Content ?? "No pude generar una respuesta en este momento.";
//    }

//    // ── Construcción del Kernel de Semantic Kernel ─────────────────────────

//    private Kernel BuildKernel()
//    {
//        var provider = _config["Chatbot:Provider"] ?? "AzureOpenAI";
//        var builder = Kernel.CreateBuilder();

//        if (string.Equals(provider, "Ollama", StringComparison.OrdinalIgnoreCase))
//        {
//            var endpoint = _config["Chatbot:Ollama:Endpoint"] ?? "http://localhost:11434";
//            var modelId = _config["Chatbot:Ollama:ModelId"] ?? "llama3.2";

//            builder.AddOllamaChatCompletion(
//                modelId: modelId,
//                endpoint: new Uri(endpoint));
//        }
//        else
//        {
//            // AzureOpenAI por defecto
//            var azureEndpoint = _config["Chatbot:AzureOpenAI:Endpoint"]
//                ?? throw new InvalidOperationException("Chatbot:AzureOpenAI:Endpoint no configurado.");
//            var apiKey = _config["Chatbot:AzureOpenAI:ApiKey"]
//                ?? throw new InvalidOperationException("Chatbot:AzureOpenAI:ApiKey no configurado.");
//            var deploymentName = _config["Chatbot:AzureOpenAI:DeploymentName"] ?? "gpt-4o";

//            builder.AddAzureOpenAIChatCompletion(
//                deploymentName: deploymentName,
//                endpoint: azureEndpoint,
//                apiKey: apiKey);
//        }

//        return builder.Build();
//    }

//    private async Task<ISemanticTextMemory?> BuildSemanticMemoryAsync()
//    {
//        try
//        {
//            var provider = _config["Chatbot:Provider"] ?? "AzureOpenAI";
//            var vectorStoreProvider = _config["Chatbot:VectorStore:Provider"] ?? "Qdrant";
//            var qdrantEndpoint = _config["Chatbot:VectorStore:Endpoint"] ?? "http://localhost:6333";

//            IMemoryStore memoryStore;

//            // Always use QdrantMemoryStore; if Qdrant is unavailable the outer try/catch handles it gracefully
//            memoryStore = new QdrantMemoryStore(
//                endpoint: qdrantEndpoint,
//                vectorSize: EmbeddingDimension);

//            ITextEmbeddingGenerationService embeddingService;

//            if (string.Equals(provider, "Ollama", StringComparison.OrdinalIgnoreCase))
//            {
//                var endpoint = _config["Chatbot:Ollama:Endpoint"] ?? "http://localhost:11434";
//                // OllamaTextEmbeddingGenerationService is deprecated but functional; use nomic-embed-text for embeddings
//#pragma warning disable CS0618
//                embeddingService = new OllamaTextEmbeddingGenerationService(
//                    modelId: "nomic-embed-text",
//                    endpoint: new Uri(endpoint));
//#pragma warning restore CS0618
//            }
//            else
//            {
//                var azureEndpoint = _config["Chatbot:AzureOpenAI:Endpoint"] ?? string.Empty;
//                var apiKey = _config["Chatbot:AzureOpenAI:ApiKey"] ?? string.Empty;

//                if (string.IsNullOrWhiteSpace(azureEndpoint) || string.IsNullOrWhiteSpace(apiKey)
//                    || apiKey == "CONFIGURAR_EN_PRODUCCION")
//                {
//                    _logger.LogWarning("AzureOpenAI no configurado. Usando memoria volátil sin embeddings reales.");
//                    return null;
//                }

//                embeddingService = new AzureOpenAITextEmbeddingGenerationService(
//                    deploymentName: "text-embedding-ada-002",
//                    endpoint: azureEndpoint,
//                    apiKey: apiKey);
//            }

//            return new SemanticTextMemory(memoryStore, embeddingService);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogWarning(ex, "No se pudo inicializar el vector store.");
//            return null;
//        }
//    }

//    // ── Helpers ────────────────────────────────────────────────────────────

//    private static string CombinarContexto(
//        string datosEstructurados,
//        List<MemoryQueryResult> fragmentosSemanticos)
//    {
//        var sb = new System.Text.StringBuilder();

//        if (!string.IsNullOrWhiteSpace(datosEstructurados))
//            sb.AppendLine(datosEstructurados);

//        if (fragmentosSemanticos.Any())
//        {
//            sb.AppendLine("=== CONTEXTO SEMÁNTICO ADICIONAL ===");
//            foreach (var f in fragmentosSemanticos)
//                sb.AppendLine(f.Metadata.Text);
//        }

//        return sb.ToString().Trim();
//    }

//    private static bool IsLlmUnavailable(HttpRequestException ex)
//        => ex.StatusCode is System.Net.HttpStatusCode.ServiceUnavailable
//            or System.Net.HttpStatusCode.TooManyRequests
//            or System.Net.HttpStatusCode.GatewayTimeout
//            or System.Net.HttpStatusCode.BadGateway
//            || ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase)
//            || ex.Message.Contains("quota", StringComparison.OrdinalIgnoreCase);
//}

///// <summary>
///// Excepción lanzada cuando el LLM no está disponible (timeout, cuota excedida, etc.).
///// El middleware la convierte en HTTP 503.
///// </summary>
//public class LlmUnavailableException : Exception
//{
//    public LlmUnavailableException(string message) : base(message) { }
//}
