using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IPromGeneralRepository
{
    Task<PromGeneral> CreateAsync(PromGeneral promGeneral);
    Task<PromGeneral?> GetByAlumnoYExamenAsync(int alumnoId, int examenId);
    Task<PromGeneral?> GetByAlumnoYAulaAsync(int alumnoId, string aula);
    Task<PromGeneral> UpdateAsync(PromGeneral promGeneral);
    Task<List<PromGeneral>> GetByCursoAsync(string aula);
}
