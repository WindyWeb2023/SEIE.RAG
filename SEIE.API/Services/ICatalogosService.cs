using SEIE.API.DTOs.Catalogos;

namespace SEIE.API.Services;

public interface ICatalogosService
{
    // Filiales
    Task<IEnumerable<FilialDto>> GetAllFilialesAsync();
    Task<FilialDto> GetFilialByIdAsync(int id);
    Task<FilialDto> CreateFilialAsync(CrearFilialDto dto);
    Task<FilialDto> UpdateFilialAsync(int id, CrearFilialDto dto);

    // Idiomas
    Task<IEnumerable<IdiomaDto>> GetAllIdiomasAsync();
    Task<IdiomaDto> GetIdiomaByIdAsync(int id);
    Task<IdiomaDto> CreateIdiomaAsync(CrearIdiomaDto dto);
    Task<IdiomaDto> UpdateIdiomaAsync(int id, CrearIdiomaDto dto);

    // Grados
    Task<IEnumerable<GradoDto>> GetAllGradosAsync();
    Task<GradoDto> GetGradoByIdAsync(int id);
    Task<GradoDto> CreateGradoAsync(CrearGradoDto dto);
    Task<GradoDto> UpdateGradoAsync(int id, CrearGradoDto dto);

    // Becas
    Task<IEnumerable<BecaDto>> GetAllBecasAsync();
    Task<BecaDto> GetBecaByIdAsync(int id);
    Task<BecaDto> CreateBecaAsync(CrearBecaDto dto);
    Task<BecaDto> UpdateBecaAsync(int id, CrearBecaDto dto);

    // Modulos
    Task<IEnumerable<ModuloDto>> GetAllModulosAsync();
    Task<ModuloDto> GetModuloByIdAsync(string id);
    Task<ModuloDto> CreateModuloAsync(CrearModuloDto dto);
    Task<ModuloDto> UpdateModuloAsync(string id, CrearModuloDto dto);

    // Horarios
    Task<IEnumerable<HorarioDto>> GetAllHorariosAsync();
    Task<HorarioDto> GetHorarioByIdAsync(int id);
    Task<HorarioDto> CreateHorarioAsync(CrearHorarioDto dto);
    Task<HorarioDto> UpdateHorarioAsync(int id, CrearHorarioDto dto);

    // Libros
    Task<IEnumerable<LibroDto>> GetAllLibrosAsync();
    Task<LibroDto> GetLibroByIdAsync(int id);
    Task<LibroDto> CreateLibroAsync(CrearLibroDto dto);
    Task<LibroDto> UpdateLibroAsync(int id, CrearLibroDto dto);
}
