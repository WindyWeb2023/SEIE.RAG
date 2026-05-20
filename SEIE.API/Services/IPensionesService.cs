using SEIE.API.DTOs.Pensiones;

namespace SEIE.API.Services;

public interface IPensionesService
{
    Task<PensionDto> CreatePensionAsync(CrearPensionDto dto);
    Task<PensionDto> GetByAlumnoAnioAsync(int alumnoId, string anio);
    Task<PensionDto> PagarMesesAsync(int id, PagarMesesDto dto);
    Task<PensionDto> GetByIdAsync(int id);
}
