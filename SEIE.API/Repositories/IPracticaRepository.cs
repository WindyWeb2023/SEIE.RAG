using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IPracticaRepository
{
    Task<Practica> CreateAsync(Practica practica);
    Task<Practica?> GetByIdAsync(int id);
    Task<Practica> UpdateAsync(Practica practica);
    Task<List<Practica>> GetByAlumnoYAulaAsync(int alumnoId, string aula);
}
