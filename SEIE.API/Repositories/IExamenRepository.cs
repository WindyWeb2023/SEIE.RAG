using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IExamenRepository
{
    Task<Examen> CreateAsync(Examen examen);
    Task<Examen?> GetByIdAsync(int id);
    Task<Examen> UpdateAsync(Examen examen);
    Task<List<Examen>> GetByAlumnoYAulaAsync(int alumnoId, string aula);
}
