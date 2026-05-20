using SEIE.API.DTOs.Docentes;
using SEIE.API.Exceptions;
using SEIE.API.Models;
using SEIE.API.Repositories;

namespace SEIE.API.Services;

public class DocentesService : IDocentesService
{
    private readonly IDocenteRepository _repo;

    public DocentesService(IDocenteRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<DocenteDto>> GetAllAsync()
    {
        var docentes = await _repo.GetAllAsync();
        return docentes.Select(MapToDto);
    }

    public async Task<DocenteDto> GetByIdAsync(int id)
    {
        var docente = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Docente con id {id} no encontrado.", 404);
        return MapToDto(docente);
    }

    public async Task<DocenteDto> CreateAsync(CrearDocenteDto dto)
    {
        if (await _repo.ExisteCiAsync(dto.Ci))
            throw new DomainException($"Ya existe un docente con el CI {dto.Ci}.", 409);

        if (await _repo.ExisteLoginAsync(dto.Login))
            throw new DomainException($"El login '{dto.Login}' ya está en uso.", 409);

        var docente = new Docente
        {
            NombreDoc = dto.NombreDoc,
            ApellidoDoc = dto.ApellidoDoc,
            IdFilial = dto.IdFilial,
            Ci = dto.Ci,
            Telefono = dto.Telefono,
            IdGrado = dto.IdGrado,
            IdRol = dto.IdRol,
            Login = dto.Login,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        var created = await _repo.CreateAsync(docente);
        var withNav = await _repo.GetByIdAsync(created.IdDocente)!;
        return MapToDto(withNav!);
    }

    public async Task<DocenteDto> UpdateAsync(int id, ActualizarDocenteDto dto)
    {
        var docente = await _repo.GetByIdAsync(id)
            ?? throw new DomainException($"Docente con id {id} no encontrado.", 404);

        if (await _repo.ExisteCiAsync(dto.Ci, id))
            throw new DomainException($"Ya existe un docente con el CI {dto.Ci}.", 409);

        if (await _repo.ExisteLoginAsync(dto.Login, id))
            throw new DomainException($"El login '{dto.Login}' ya está en uso.", 409);

        var tracked = new Docente
        {
            IdDocente = id,
            NombreDoc = dto.NombreDoc,
            ApellidoDoc = dto.ApellidoDoc,
            IdFilial = dto.IdFilial,
            Ci = dto.Ci,
            Telefono = dto.Telefono,
            IdGrado = dto.IdGrado,
            IdRol = docente.IdRol,
            Login = dto.Login,
            PasswordHash = docente.PasswordHash
        };

        await _repo.UpdateAsync(tracked);
        var updated = await _repo.GetByIdAsync(id)!;
        return MapToDto(updated!);
    }

    private static DocenteDto MapToDto(Docente d) => new(
        d.IdDocente,
        d.NombreDoc,
        d.ApellidoDoc,
        d.Filial?.NombreFilial ?? string.Empty,
        d.Ci,
        d.Telefono,
        d.Grado?.NombreGrado ?? string.Empty,
        d.Login);
}
