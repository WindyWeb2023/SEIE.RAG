using SEIE.API.DTOs.Cursos;

namespace SEIE.API.Services;

public interface ICursosService
{
    Task<IEnumerable<CursoDto>> GetAllAsync();
    Task<CursoDto> GetByIdAsync(int id);
    Task<CursoDto> CreateAsync(CrearCursoDto dto);
    Task<CursoDto> UpdateAsync(int id, ActualizarCursoDto dto);
}
