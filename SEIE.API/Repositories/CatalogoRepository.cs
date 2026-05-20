using Microsoft.EntityFrameworkCore;
using SEIE.API.Data;
using SEIE.API.Models;

namespace SEIE.API.Repositories;

public class CatalogoRepository : ICatalogoRepository
{
    private readonly DataContext _db;

    public CatalogoRepository(DataContext db)
    {
        _db = db;
    }

    // ── Filiales ───────────────────────────────────────────────────────────

    public async Task<IEnumerable<Filial>> GetAllFilialesAsync()
        => await _db.Filiales.ToListAsync();

    public async Task<Filial?> GetFilialByIdAsync(int id)
        => await _db.Filiales.FindAsync(id);

    public async Task<bool> ExisteNombreFilialAsync(string nombre, int? excludeId = null)
        => await _db.Filiales.AnyAsync(f =>
            f.NombreFilial == nombre && (excludeId == null || f.IdFilial != excludeId));

    public async Task<Filial> CreateFilialAsync(Filial filial)
    {
        _db.Filiales.Add(filial);
        await _db.SaveChangesAsync();
        return filial;
    }

    public async Task<Filial> UpdateFilialAsync(Filial filial)
    {
        _db.Filiales.Update(filial);
        await _db.SaveChangesAsync();
        return filial;
    }

    // ── Idiomas ────────────────────────────────────────────────────────────

    public async Task<IEnumerable<Idioma>> GetAllIdiomasAsync()
        => await _db.Idiomas.ToListAsync();

    public async Task<Idioma?> GetIdiomaByIdAsync(int id)
        => await _db.Idiomas.FindAsync(id);

    public async Task<bool> ExisteNombreIdiomaAsync(string nombre, int? excludeId = null)
        => await _db.Idiomas.AnyAsync(i =>
            i.NombreIdioma == nombre && (excludeId == null || i.IdIdioma != excludeId));

    public async Task<Idioma> CreateIdiomaAsync(Idioma idioma)
    {
        _db.Idiomas.Add(idioma);
        await _db.SaveChangesAsync();
        return idioma;
    }

    public async Task<Idioma> UpdateIdiomaAsync(Idioma idioma)
    {
        _db.Idiomas.Update(idioma);
        await _db.SaveChangesAsync();
        return idioma;
    }

    // ── Grados ─────────────────────────────────────────────────────────────

    public async Task<IEnumerable<Grado>> GetAllGradosAsync()
        => await _db.Grados.ToListAsync();

    public async Task<Grado?> GetGradoByIdAsync(int id)
        => await _db.Grados.FindAsync(id);

    public async Task<bool> ExisteNombreGradoAsync(string nombre, int? excludeId = null)
        => await _db.Grados.AnyAsync(g =>
            g.NombreGrado == nombre && (excludeId == null || g.IdGrado != excludeId));

    public async Task<Grado> CreateGradoAsync(Grado grado)
    {
        _db.Grados.Add(grado);
        await _db.SaveChangesAsync();
        return grado;
    }

    public async Task<Grado> UpdateGradoAsync(Grado grado)
    {
        _db.Grados.Update(grado);
        await _db.SaveChangesAsync();
        return grado;
    }

    // ── Becas ──────────────────────────────────────────────────────────────

    public async Task<IEnumerable<Beca>> GetAllBecasAsync()
        => await _db.Becas.ToListAsync();

    public async Task<Beca?> GetBecaByIdAsync(int id)
        => await _db.Becas.FindAsync(id);

    public async Task<bool> ExisteNombreBecaAsync(string nombre, int? excludeId = null)
        => await _db.Becas.AnyAsync(b =>
            b.NombreBeca == nombre && (excludeId == null || b.IdBeca != excludeId));

    public async Task<Beca> CreateBecaAsync(Beca beca)
    {
        _db.Becas.Add(beca);
        await _db.SaveChangesAsync();
        return beca;
    }

    public async Task<Beca> UpdateBecaAsync(Beca beca)
    {
        _db.Becas.Update(beca);
        await _db.SaveChangesAsync();
        return beca;
    }

    // ── Modulos ────────────────────────────────────────────────────────────

    public async Task<IEnumerable<Modulo>> GetAllModulosAsync()
        => await _db.Modulos.ToListAsync();

    public async Task<Modulo?> GetModuloByIdAsync(string id)
        => await _db.Modulos.FindAsync(id);

    public async Task<bool> ExisteNombreModuloAsync(string nombre, string? excludeId = null)
        => await _db.Modulos.AnyAsync(m =>
            m.NombreModulo == nombre && (excludeId == null || m.IdModulo != excludeId));

    public async Task<Modulo> CreateModuloAsync(Modulo modulo)
    {
        _db.Modulos.Add(modulo);
        await _db.SaveChangesAsync();
        return modulo;
    }

    public async Task<Modulo> UpdateModuloAsync(Modulo modulo)
    {
        _db.Modulos.Update(modulo);
        await _db.SaveChangesAsync();
        return modulo;
    }

    // ── Horarios ───────────────────────────────────────────────────────────

    public async Task<IEnumerable<Horario>> GetAllHorariosAsync()
        => await _db.Horarios.ToListAsync();

    public async Task<Horario?> GetHorarioByIdAsync(int id)
        => await _db.Horarios.FindAsync(id);

    public async Task<bool> ExisteNombreHorarioAsync(string turno, string hora, int? excludeId = null)
        => await _db.Horarios.AnyAsync(h =>
            h.Turno == turno && h.Hora == hora && (excludeId == null || h.IdHorario != excludeId));

    public async Task<Horario> CreateHorarioAsync(Horario horario)
    {
        _db.Horarios.Add(horario);
        await _db.SaveChangesAsync();
        return horario;
    }

    public async Task<Horario> UpdateHorarioAsync(Horario horario)
    {
        _db.Horarios.Update(horario);
        await _db.SaveChangesAsync();
        return horario;
    }

    // ── Libros ─────────────────────────────────────────────────────────────

    public async Task<IEnumerable<Libro>> GetAllLibrosAsync()
        => await _db.Libros.Include(l => l.Modulo).ToListAsync();

    public async Task<Libro?> GetLibroByIdAsync(int id)
        => await _db.Libros.Include(l => l.Modulo).FirstOrDefaultAsync(l => l.IdLibro == id);

    public async Task<bool> ExisteModuloAsync(string idModulo)
        => await _db.Modulos.AnyAsync(m => m.IdModulo == idModulo);

    public async Task<Libro> CreateLibroAsync(Libro libro)
    {
        _db.Libros.Add(libro);
        await _db.SaveChangesAsync();
        return libro;
    }

    public async Task<Libro> UpdateLibroAsync(Libro libro)
    {
        _db.Libros.Update(libro);
        await _db.SaveChangesAsync();
        return libro;
    }
}
