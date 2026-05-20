using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.DTOs.Pensiones;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class PensionesService : IPensionesService
{
    private static readonly string[] MesesValidos =
    [
        "febrero", "marzo", "abril", "mayo", "junio",
        "julio", "agosto", "septiembre", "octubre", "noviembre"
    ];

    private readonly IPensionRepository _repo;
    private readonly DataContext _db;
    // CHATBOT DESHABILITADO - Implementar en versión futura
    // private readonly IChatbotService _chatbot;

    public PensionesService(IPensionRepository repo, DataContext db)
    {
        _repo = repo;
        _db = db;
        // _chatbot = chatbot;
    }

    public async Task<PensionDto> CreatePensionAsync(CrearPensionDto dto)
    {
        // Verificar que el alumno existe y cargar su beca
        var alumno = await _db.Alumnos
            .Include(a => a.Beca)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlumno == dto.IdAlumno)
            ?? throw new DomainException($"Alumno con id {dto.IdAlumno} no encontrado.", 404);

        // Validar pensión duplicada por alumno/año
        var existe = await _repo.ExistePensionAsync(dto.IdAlumno, dto.Anio);
        if (existe)
            throw new DomainException(
                $"Ya existe una pensión para el alumno {dto.IdAlumno} en el año {dto.Anio}.", 409);

        // Calcular monto con descuento de beca
        var descuento = alumno.Beca?.Descuento ?? 0;
        var montoFinal = dto.MontoBase - (dto.MontoBase * descuento / 100);

        var pension = new Pension
        {
            IdAlumno = dto.IdAlumno,
            CiAlum = dto.CiAlum,
            Fecha = dto.Fecha,
            Anio = dto.Anio,
            Febrero = "Pendiente",
            Marzo = "Pendiente",
            Abril = "Pendiente",
            Mayo = "Pendiente",
            Junio = "Pendiente",
            Julio = "Pendiente",
            Agosto = "Pendiente",
            Septiembre = "Pendiente",
            Octubre = "Pendiente",
            Noviembre = "Pendiente",
            Monto = montoFinal,
            Cantidad = 0,
            Total = 0,
            Usuario = dto.Usuario
        };

        var created = await _repo.CreateAsync(pension);
        created.Alumno = alumno;

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // await _chatbot.IndexarRegistroAsync(
        //     "pension",
        //     dto.IdAlumno,
        //     null,
        //     $"Pensión del alumno {alumno.NombreAlum} {alumno.ApellidoAlumn} para el año {dto.Anio}: " +
        //     $"monto mensual {montoFinal} | meses cancelados 0/10 | total pagado 0");

        return MapToDto(created);
    }

    public async Task<PensionDto> GetByAlumnoAnioAsync(int alumnoId, string anio)
    {
        var pension = await _repo.GetByAlumnoAnioAsync(alumnoId, anio)
            ?? throw new DomainException(
                $"No se encontró pensión para el alumno {alumnoId} en el año {anio}.", 404);

        return MapToDto(pension);
    }

    public async Task<PensionDto> GetByIdAsync(int id)
    {
        var pension = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Pensión con id {id} no encontrada.", 404);

        return MapToDto(pension);
    }

    public async Task<PensionDto> PagarMesesAsync(int id, PagarMesesDto dto)
    {
        // Cargar la pensión con tracking para actualizar
        var pension = await _db.Pensiones
            .Include(p => p.Alumno)
            .FirstOrDefaultAsync(p => p.IdPension == id)
            ?? throw new DomainException($"Pensión con id {id} no encontrada.", 404);

        // Normalizar meses a minúsculas
        var mesesSolicitados = dto.Meses
            .Select(m => m.Trim().ToLowerInvariant())
            .ToList();

        // Validar que los meses sean válidos
        foreach (var mes in mesesSolicitados)
        {
            if (!MesesValidos.Contains(mes))
                throw new DomainException($"El mes '{mes}' no es válido. Meses válidos: {string.Join(", ", MesesValidos)}.");
        }

        // Validar que ningún mes ya esté cancelado
        foreach (var mes in mesesSolicitados)
        {
            var estadoActual = ObtenerEstadoMes(pension, mes);
            if (estadoActual == "Cancelado")
                throw new DomainException($"El mes '{mes}' ya está cancelado.", 409);
        }

        // Marcar meses como cancelados
        foreach (var mes in mesesSolicitados)
        {
            EstablecerEstadoMes(pension, mes, "Cancelado");
        }

        // Recalcular cantidad y total
        pension.Cantidad = ContarMesesCancelados(pension);
        pension.Total = pension.Monto * pension.Cantidad;

        var updated = await _repo.UpdateMesesAsync(pension);

        // CHATBOT DESHABILITADO - Implementar en versión futura
        // Indexar en vector store para el chatbot RAG
        // var nombreAlumnoP = pension.Alumno is not null
        //     ? $"{pension.Alumno.NombreAlum} {pension.Alumno.ApellidoAlumn}"
        //     : $"Alumno {pension.IdAlumno}";
        // await _chatbot.IndexarRegistroAsync(
        //     "pension",
        //     pension.IdAlumno,
        //     null,
        //     $"Pensión actualizada del alumno {nombreAlumnoP} para el año {pension.Anio}: " +
        //     $"monto mensual {pension.Monto} | meses cancelados {pension.Cantidad}/10 | total pagado {pension.Total}");

        return MapToDto(updated);
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static string ObtenerEstadoMes(Pension pension, string mes) => mes switch
    {
        "febrero" => pension.Febrero ?? "Pendiente",
        "marzo" => pension.Marzo ?? "Pendiente",
        "abril" => pension.Abril ?? "Pendiente",
        "mayo" => pension.Mayo ?? "Pendiente",
        "junio" => pension.Junio ?? "Pendiente",
        "julio" => pension.Julio ?? "Pendiente",
        "agosto" => pension.Agosto ?? "Pendiente",
        "septiembre" => pension.Septiembre ?? "Pendiente",
        "octubre" => pension.Octubre ?? "Pendiente",
        "noviembre" => pension.Noviembre ?? "Pendiente",
        _ => throw new DomainException($"Mes '{mes}' no reconocido.")
    };

    private static void EstablecerEstadoMes(Pension pension, string mes, string estado)
    {
        switch (mes)
        {
            case "febrero": pension.Febrero = estado; break;
            case "marzo": pension.Marzo = estado; break;
            case "abril": pension.Abril = estado; break;
            case "mayo": pension.Mayo = estado; break;
            case "junio": pension.Junio = estado; break;
            case "julio": pension.Julio = estado; break;
            case "agosto": pension.Agosto = estado; break;
            case "septiembre": pension.Septiembre = estado; break;
            case "octubre": pension.Octubre = estado; break;
            case "noviembre": pension.Noviembre = estado; break;
        }
    }

    private static int ContarMesesCancelados(Pension pension)
    {
        var meses = new[]
        {
            pension.Febrero, pension.Marzo, pension.Abril, pension.Mayo,
            pension.Junio, pension.Julio, pension.Agosto, pension.Septiembre,
            pension.Octubre, pension.Noviembre
        };
        return meses.Count(m => m == "Cancelado");
    }

    private static PensionDto MapToDto(Pension p)
    {
        var nombre = p.Alumno?.NombreAlum ?? string.Empty;
        var apellido = p.Alumno?.ApellidoAlumn ?? string.Empty;

        return new PensionDto(
            p.IdPension,
            p.IdAlumno,
            nombre,
            apellido,
            p.Anio ?? string.Empty,
            p.Febrero ?? "Pendiente",
            p.Marzo ?? "Pendiente",
            p.Abril ?? "Pendiente",
            p.Mayo ?? "Pendiente",
            p.Junio ?? "Pendiente",
            p.Julio ?? "Pendiente",
            p.Agosto ?? "Pendiente",
            p.Septiembre ?? "Pendiente",
            p.Octubre ?? "Pendiente",
            p.Noviembre ?? "Pendiente",
            p.Monto,
            p.Cantidad,
            p.Total,
            p.Usuario ?? string.Empty,
            p.Fecha ?? string.Empty
        );
    }
}
