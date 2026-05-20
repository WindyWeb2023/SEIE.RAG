using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface ICursoRepository
{
    Task<List<Curso>> GetAllAsync();
    Task<Curso?> GetByIdAsync(int id);
    Task<Curso> CreateAsync(Curso curso);
    Task<Curso> UpdateAsync(Curso curso);
    Task<int> ContarInscritosAsync(int idAula);
}
