using SEIE.API.DTOs.Catalogos;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class CatalogosService : ICatalogosService
{
    private readonly ICatalogoRepository _repo;

    public CatalogosService(ICatalogoRepository repo)
    {
        _repo = repo;
    }

    // ── Filiales ───────────────────────────────────────────────────────────

    public async Task<IEnumerable<FilialDto>> GetAllFilialesAsync()
    {
        var filiales = await _repo.GetAllFilialesAsync();
        return filiales.Select(f => new FilialDto(f.IdFilial, f.NombreFilial));
    }

    public async Task<FilialDto> GetFilialByIdAsync(int id)
    {
        var filial = await _repo.GetFilialByIdAsync(id)
            ?? throw new DomainException($"Filial con id {id} no encontrada.", 404);
        return new FilialDto(filial.IdFilial, filial.NombreFilial);
    }

    public async Task<FilialDto> CreateFilialAsync(CrearFilialDto dto)
    {
        if (await _repo.ExisteNombreFilialAsync(dto.NombreFilial))
            throw new DomainException($"Ya existe una filial con el nombre '{dto.NombreFilial}'.", 409);

        var filial = new Filial { NombreFilial = dto.NombreFilial };
        var created = await _repo.CreateFilialAsync(filial);
        return new FilialDto(created.IdFilial, created.NombreFilial);
    }

    public async Task<FilialDto> UpdateFilialAsync(int id, CrearFilialDto dto)
    {
        var filial = await _repo.GetFilialByIdAsync(id)
            ?? throw new DomainException($"Filial con id {id} no encontrada.", 404);

        if (await _repo.ExisteNombreFilialAsync(dto.NombreFilial, id))
            throw new DomainException($"Ya existe una filial con el nombre '{dto.NombreFilial}'.", 409);

        filial.NombreFilial = dto.NombreFilial;
        var updated = await _repo.UpdateFilialAsync(filial);
        return new FilialDto(updated.IdFilial, updated.NombreFilial);
    }

    // ── Idiomas ────────────────────────────────────────────────────────────

    public async Task<IEnumerable<IdiomaDto>> GetAllIdiomasAsync()
    {
        var idiomas = await _repo.GetAllIdiomasAsync();
        return idiomas.Select(i => new IdiomaDto(i.IdIdioma, i.NombreIdioma));
    }

    public async Task<IdiomaDto> GetIdiomaByIdAsync(int id)
    {
        var idioma = await _repo.GetIdiomaByIdAsync(id)
            ?? throw new DomainException($"Idioma con id {id} no encontrado.", 404);
        return new IdiomaDto(idioma.IdIdioma, idioma.NombreIdioma);
    }

    public async Task<IdiomaDto> CreateIdiomaAsync(CrearIdiomaDto dto)
    {
        if (await _repo.ExisteNombreIdiomaAsync(dto.NombreIdioma))
            throw new DomainException($"Ya existe un idioma con el nombre '{dto.NombreIdioma}'.", 409);

        var idioma = new Idioma { NombreIdioma = dto.NombreIdioma };
        var created = await _repo.CreateIdiomaAsync(idioma);
        return new IdiomaDto(created.IdIdioma, created.NombreIdioma);
    }

    public async Task<IdiomaDto> UpdateIdiomaAsync(int id, CrearIdiomaDto dto)
    {
        var idioma = await _repo.GetIdiomaByIdAsync(id)
            ?? throw new DomainException($"Idioma con id {id} no encontrado.", 404);

        if (await _repo.ExisteNombreIdiomaAsync(dto.NombreIdioma, id))
            throw new DomainException($"Ya existe un idioma con el nombre '{dto.NombreIdioma}'.", 409);

        idioma.NombreIdioma = dto.NombreIdioma;
        var updated = await _repo.UpdateIdiomaAsync(idioma);
        return new IdiomaDto(updated.IdIdioma, updated.NombreIdioma);
    }

    // ── Grados ─────────────────────────────────────────────────────────────

    public async Task<IEnumerable<GradoDto>> GetAllGradosAsync()
    {
        var grados = await _repo.GetAllGradosAsync();
        return grados.Select(g => new GradoDto(g.IdGrado, g.NombreGrado));
    }

    public async Task<GradoDto> GetGradoByIdAsync(int id)
    {
        var grado = await _repo.GetGradoByIdAsync(id)
            ?? throw new DomainException($"Grado con id {id} no encontrado.", 404);
        return new GradoDto(grado.IdGrado, grado.NombreGrado);
    }

    public async Task<GradoDto> CreateGradoAsync(CrearGradoDto dto)
    {
        if (await _repo.ExisteNombreGradoAsync(dto.NombreGrado))
            throw new DomainException($"Ya existe un grado con el nombre '{dto.NombreGrado}'.", 409);

        var grado = new Grado { NombreGrado = dto.NombreGrado };
        var created = await _repo.CreateGradoAsync(grado);
        return new GradoDto(created.IdGrado, created.NombreGrado);
    }

    public async Task<GradoDto> UpdateGradoAsync(int id, CrearGradoDto dto)
    {
        var grado = await _repo.GetGradoByIdAsync(id)
            ?? throw new DomainException($"Grado con id {id} no encontrado.", 404);

        if (await _repo.ExisteNombreGradoAsync(dto.NombreGrado, id))
            throw new DomainException($"Ya existe un grado con el nombre '{dto.NombreGrado}'.", 409);

        grado.NombreGrado = dto.NombreGrado;
        var updated = await _repo.UpdateGradoAsync(grado);
        return new GradoDto(updated.IdGrado, updated.NombreGrado);
    }

    // ── Becas ──────────────────────────────────────────────────────────────

    public async Task<IEnumerable<BecaDto>> GetAllBecasAsync()
    {
        var becas = await _repo.GetAllBecasAsync();
        return becas.Select(b => new BecaDto(b.IdBeca, b.NombreBeca, b.Descuento));
    }

    public async Task<BecaDto> GetBecaByIdAsync(int id)
    {
        var beca = await _repo.GetBecaByIdAsync(id)
            ?? throw new DomainException($"Beca con id {id} no encontrada.", 404);
        return new BecaDto(beca.IdBeca, beca.NombreBeca, beca.Descuento);
    }

    public async Task<BecaDto> CreateBecaAsync(CrearBecaDto dto)
    {
        if (await _repo.ExisteNombreBecaAsync(dto.NombreBeca))
            throw new DomainException($"Ya existe una beca con el nombre '{dto.NombreBeca}'.", 409);

        var beca = new Beca { NombreBeca = dto.NombreBeca, Descuento = dto.Descuento };
        var created = await _repo.CreateBecaAsync(beca);
        return new BecaDto(created.IdBeca, created.NombreBeca, created.Descuento);
    }

    public async Task<BecaDto> UpdateBecaAsync(int id, CrearBecaDto dto)
    {
        var beca = await _repo.GetBecaByIdAsync(id)
            ?? throw new DomainException($"Beca con id {id} no encontrada.", 404);

        if (await _repo.ExisteNombreBecaAsync(dto.NombreBeca, id))
            throw new DomainException($"Ya existe una beca con el nombre '{dto.NombreBeca}'.", 409);

        beca.NombreBeca = dto.NombreBeca;
        beca.Descuento = dto.Descuento;
        var updated = await _repo.UpdateBecaAsync(beca);
        return new BecaDto(updated.IdBeca, updated.NombreBeca, updated.Descuento);
    }

    // ── Modulos ────────────────────────────────────────────────────────────

    public async Task<IEnumerable<ModuloDto>> GetAllModulosAsync()
    {
        var modulos = await _repo.GetAllModulosAsync();
        return modulos.Select(m => new ModuloDto(m.IdModulo, m.NombreModulo));
    }

    public async Task<ModuloDto> GetModuloByIdAsync(string id)
    {
        var modulo = await _repo.GetModuloByIdAsync(id)
            ?? throw new DomainException($"Módulo con id '{id}' no encontrado.", 404);
        return new ModuloDto(modulo.IdModulo, modulo.NombreModulo);
    }

    public async Task<ModuloDto> CreateModuloAsync(CrearModuloDto dto)
    {
        if (await _repo.ExisteNombreModuloAsync(dto.NombreModulo))
            throw new DomainException($"Ya existe un módulo con el nombre '{dto.NombreModulo}'.", 409);

        var modulo = new Modulo { IdModulo = dto.IdModulo, NombreModulo = dto.NombreModulo };
        var created = await _repo.CreateModuloAsync(modulo);
        return new ModuloDto(created.IdModulo, created.NombreModulo);
    }

    public async Task<ModuloDto> UpdateModuloAsync(string id, CrearModuloDto dto)
    {
        var modulo = await _repo.GetModuloByIdAsync(id)
            ?? throw new DomainException($"Módulo con id '{id}' no encontrado.", 404);

        if (await _repo.ExisteNombreModuloAsync(dto.NombreModulo, id))
            throw new DomainException($"Ya existe un módulo con el nombre '{dto.NombreModulo}'.", 409);

        modulo.NombreModulo = dto.NombreModulo;
        var updated = await _repo.UpdateModuloAsync(modulo);
        return new ModuloDto(updated.IdModulo, updated.NombreModulo);
    }

    // ── Horarios ───────────────────────────────────────────────────────────

    public async Task<IEnumerable<HorarioDto>> GetAllHorariosAsync()
    {
        var horarios = await _repo.GetAllHorariosAsync();
        return horarios.Select(h => new HorarioDto(h.IdHorario, h.Turno, h.Hora));
    }

    public async Task<HorarioDto> GetHorarioByIdAsync(int id)
    {
        var horario = await _repo.GetHorarioByIdAsync(id)
            ?? throw new DomainException($"Horario con id {id} no encontrado.", 404);
        return new HorarioDto(horario.IdHorario, horario.Turno, horario.Hora);
    }

    public async Task<HorarioDto> CreateHorarioAsync(CrearHorarioDto dto)
    {
        if (await _repo.ExisteNombreHorarioAsync(dto.Turno, dto.Hora))
            throw new DomainException($"Ya existe un horario con turno '{dto.Turno}' y hora '{dto.Hora}'.", 409);

        var horario = new Horario { Turno = dto.Turno, Hora = dto.Hora };
        var created = await _repo.CreateHorarioAsync(horario);
        return new HorarioDto(created.IdHorario, created.Turno, created.Hora);
    }

    public async Task<HorarioDto> UpdateHorarioAsync(int id, CrearHorarioDto dto)
    {
        var horario = await _repo.GetHorarioByIdAsync(id)
            ?? throw new DomainException($"Horario con id {id} no encontrado.", 404);

        if (await _repo.ExisteNombreHorarioAsync(dto.Turno, dto.Hora, id))
            throw new DomainException($"Ya existe un horario con turno '{dto.Turno}' y hora '{dto.Hora}'.", 409);

        horario.Turno = dto.Turno;
        horario.Hora = dto.Hora;
        var updated = await _repo.UpdateHorarioAsync(horario);
        return new HorarioDto(updated.IdHorario, updated.Turno, updated.Hora);
    }

    // ── Libros ─────────────────────────────────────────────────────────────

    public async Task<IEnumerable<LibroDto>> GetAllLibrosAsync()
    {
        var libros = await _repo.GetAllLibrosAsync();
        return libros.Select(l => new LibroDto(l.IdLibro, l.NombreLibro, l.PrecioLibro, l.Modulo?.NombreModulo ?? string.Empty));
    }

    public async Task<LibroDto> GetLibroByIdAsync(int id)
    {
        var libro = await _repo.GetLibroByIdAsync(id)
            ?? throw new DomainException($"Libro con id {id} no encontrado.", 404);
        return new LibroDto(libro.IdLibro, libro.NombreLibro, libro.PrecioLibro, libro.Modulo?.NombreModulo ?? string.Empty);
    }

    public async Task<LibroDto> CreateLibroAsync(CrearLibroDto dto)
    {
        if (!await _repo.ExisteModuloAsync(dto.IdModulo))
            throw new DomainException($"El módulo con id '{dto.IdModulo}' no existe.", 400);

        var libro = new Libro
        {
            NombreLibro = dto.NombreLibro,
            PrecioLibro = dto.PrecioLibro,
            IdModulo = dto.IdModulo
        };
        var created = await _repo.CreateLibroAsync(libro);
        var createdWithModulo = await _repo.GetLibroByIdAsync(created.IdLibro)!;
        return new LibroDto(createdWithModulo!.IdLibro, createdWithModulo.NombreLibro, createdWithModulo.PrecioLibro, createdWithModulo.Modulo?.NombreModulo ?? string.Empty);
    }

    public async Task<LibroDto> UpdateLibroAsync(int id, CrearLibroDto dto)
    {
        var libro = await _repo.GetLibroByIdAsync(id)
            ?? throw new DomainException($"Libro con id {id} no encontrado.", 404);

        if (!await _repo.ExisteModuloAsync(dto.IdModulo))
            throw new DomainException($"El módulo con id '{dto.IdModulo}' no existe.", 400);

        libro.NombreLibro = dto.NombreLibro;
        libro.PrecioLibro = dto.PrecioLibro;
        libro.IdModulo = dto.IdModulo;
        var updated = await _repo.UpdateLibroAsync(libro);
        var updatedWithModulo = await _repo.GetLibroByIdAsync(updated.IdLibro)!;
        return new LibroDto(updatedWithModulo!.IdLibro, updatedWithModulo.NombreLibro, updatedWithModulo.PrecioLibro, updatedWithModulo.Modulo?.NombreModulo ?? string.Empty);
    }
}
