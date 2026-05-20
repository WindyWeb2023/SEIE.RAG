using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IDocenteRepository
{
    Task<List<Docente>> GetAllAsync();
    Task<Docente?> GetByIdAsync(int id);
    Task<bool> ExisteCiAsync(string ci, int? excludeId = null);
    Task<bool> ExisteLoginAsync(string login, int? excludeId = null);
    Task<Docente> CreateAsync(Docente docente);
    Task<Docente> UpdateAsync(Docente docente);
}
