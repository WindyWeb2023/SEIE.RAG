using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IAlumnoRepository
{
    Task<(List<Alumno> Items, int Total)> GetPaginadoAsync(int pagina, int tamanoPagina);
    Task<Alumno?> GetByIdAsync(int id);
    Task<Alumno?> GetByCiAsync(int ci);
    Task<Alumno> CreateAsync(Alumno alumno);
    Task<Alumno> UpdateAsync(Alumno alumno);
    Task DeleteAsync(int id);
    Task<bool> ExisteCiAsync(int ci, int? excludeId = null);
    Task<bool> TieneInscripcionesActivasAsync(int alumnoId);
}
