using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface IPensionRepository
{
    Task<Pension> CreateAsync(Pension pension);
    Task<Pension?> GetByAlumnoAnioAsync(int alumnoId, string anio);
    Task<Pension?> GetByIdAsync(int id);
    Task<Pension> UpdateMesesAsync(Pension pension);
    Task<bool> ExistePensionAsync(int alumnoId, string anio);
}
