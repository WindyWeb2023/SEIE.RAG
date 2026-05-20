using SEIE.API.DTOs.Docentes;

namespace SEIE.API.Services;

public interface IDocentesService
{
    Task<IEnumerable<DocenteDto>> GetAllAsync();
    Task<DocenteDto> GetByIdAsync(int id);
    Task<DocenteDto> CreateAsync(CrearDocenteDto dto);
    Task<DocenteDto> UpdateAsync(int id, ActualizarDocenteDto dto);
}
