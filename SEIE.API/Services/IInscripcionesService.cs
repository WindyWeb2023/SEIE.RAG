using SEIE.API.DTOs.Inscripciones;

namespace SEIE.API.Services;

public interface IInscripcionesService
{
    Task<InscripcionDto> CreateAsync(CrearInscripcionDto dto);
    Task<List<InscripcionDto>> GetByAlumnoAsync(int alumnoId);
    Task<List<AlumnoCursoDto>> GetByCursoAsync(int cursoId);
}
