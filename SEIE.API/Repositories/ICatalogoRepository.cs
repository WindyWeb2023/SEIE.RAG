using SEIE.API.Models;

namespace SEIE.API.Repositories;

public interface ICatalogoRepository
{
    // Filiales
    Task<IEnumerable<Filial>> GetAllFilialesAsync();
    Task<Filial?> GetFilialByIdAsync(int id);
    Task<bool> ExisteNombreFilialAsync(string nombre, int? excludeId = null);
    Task<Filial> CreateFilialAsync(Filial filial);
    Task<Filial> UpdateFilialAsync(Filial filial);

    // Idiomas
    Task<IEnumerable<Idioma>> GetAllIdiomasAsync();
    Task<Idioma?> GetIdiomaByIdAsync(int id);
    Task<bool> ExisteNombreIdiomaAsync(string nombre, int? excludeId = null);
    Task<Idioma> CreateIdiomaAsync(Idioma idioma);
    Task<Idioma> UpdateIdiomaAsync(Idioma idioma);

    // Grados
    Task<IEnumerable<Grado>> GetAllGradosAsync();
    Task<Grado?> GetGradoByIdAsync(int id);
    Task<bool> ExisteNombreGradoAsync(string nombre, int? excludeId = null);
    Task<Grado> CreateGradoAsync(Grado grado);
    Task<Grado> UpdateGradoAsync(Grado grado);

    // Becas
    Task<IEnumerable<Beca>> GetAllBecasAsync();
    Task<Beca?> GetBecaByIdAsync(int id);
    Task<bool> ExisteNombreBecaAsync(string nombre, int? excludeId = null);
    Task<Beca> CreateBecaAsync(Beca beca);
    Task<Beca> UpdateBecaAsync(Beca beca);

    // Modulos
    Task<IEnumerable<Modulo>> GetAllModulosAsync();
    Task<Modulo?> GetModuloByIdAsync(string id);
    Task<bool> ExisteNombreModuloAsync(string nombre, string? excludeId = null);
    Task<Modulo> CreateModuloAsync(Modulo modulo);
    Task<Modulo> UpdateModuloAsync(Modulo modulo);

    // Horarios
    Task<IEnumerable<Horario>> GetAllHorariosAsync();
    Task<Horario?> GetHorarioByIdAsync(int id);
    Task<bool> ExisteNombreHorarioAsync(string turno, string hora, int? excludeId = null);
    Task<Horario> CreateHorarioAsync(Horario horario);
    Task<Horario> UpdateHorarioAsync(Horario horario);

    // Libros
    Task<IEnumerable<Libro>> GetAllLibrosAsync();
    Task<Libro?> GetLibroByIdAsync(int id);
    Task<bool> ExisteModuloAsync(string idModulo);
    Task<Libro> CreateLibroAsync(Libro libro);
    Task<Libro> UpdateLibroAsync(Libro libro);
}
