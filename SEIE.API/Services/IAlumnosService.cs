using SEIE.API.DTOs.Alumnos;

namespace SEIE.API.Services;

public interface IAlumnosService
{
    Task<AlumnoPaginadoDto> GetPaginadoAsync(int pagina, int tamanoPagina);
    Task<AlumnoDto> GetByIdAsync(int id);
    Task<AlumnoDto> GetByCiAsync(int ci);
    Task<AlumnoDto> CreateAsync(CrearAlumnoDto dto);
    Task<AlumnoDto> UpdateAsync(int id, ActualizarAlumnoDto dto);
    Task DeleteAsync(int id);
}
