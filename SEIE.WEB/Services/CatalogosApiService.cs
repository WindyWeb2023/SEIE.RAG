using System.Net.Http.Json;

namespace SEIE.WEB.Services;

// DTOs matching SEIE.API exactly
public record FilialDto(int IdFilial, string NombreFilial);
public record CrearFilialDto(string NombreFilial);

public record IdiomaDto(int IdIdioma, string NombreIdioma);
public record CrearIdiomaDto(string NombreIdioma);

public record GradoDto(int IdGrado, string NombreGrado);
public record CrearGradoDto(string NombreGrado);

public record BecaDto(int IdBeca, string NombreBeca, int Descuento);
public record CrearBecaDto(string NombreBeca, int Descuento);

public record ModuloDto(string IdModulo, string NombreModulo);
public record CrearModuloDto(string IdModulo, string NombreModulo);

public record HorarioDto(int IdHorario, string Turno, string Hora);
public record CrearHorarioDto(string Turno, string Hora);

public record LibroDto(int IdLibro, string NombreLibro, int PrecioLibro, string NombreModulo);
public record CrearLibroDto(string NombreLibro, int PrecioLibro, string IdModulo);

public class CatalogosApiService
{
    private readonly HttpClient _http;
    public CatalogosApiService(HttpClient http) => _http = http;

    // Filiales
    public Task<List<FilialDto>?> GetFilialesAsync() => _http.GetFromJsonAsync<List<FilialDto>>("api/catalogos/filiales");
    public Task<HttpResponseMessage> CrearFilialAsync(CrearFilialDto dto) => _http.PostAsJsonAsync("api/catalogos/filiales", dto);
    public Task<HttpResponseMessage> ActualizarFilialAsync(int id, CrearFilialDto dto) => _http.PutAsJsonAsync($"api/catalogos/filiales/{id}", dto);

    // Idiomas
    public Task<List<IdiomaDto>?> GetIdiomasAsync() => _http.GetFromJsonAsync<List<IdiomaDto>>("api/catalogos/idiomas");
    public Task<HttpResponseMessage> CrearIdiomaAsync(CrearIdiomaDto dto) => _http.PostAsJsonAsync("api/catalogos/idiomas", dto);
    public Task<HttpResponseMessage> ActualizarIdiomaAsync(int id, CrearIdiomaDto dto) => _http.PutAsJsonAsync($"api/catalogos/idiomas/{id}", dto);

    // Grados
    public Task<List<GradoDto>?> GetGradosAsync() => _http.GetFromJsonAsync<List<GradoDto>>("api/catalogos/grados");
    public Task<HttpResponseMessage> CrearGradoAsync(CrearGradoDto dto) => _http.PostAsJsonAsync("api/catalogos/grados", dto);
    public Task<HttpResponseMessage> ActualizarGradoAsync(int id, CrearGradoDto dto) => _http.PutAsJsonAsync($"api/catalogos/grados/{id}", dto);

    // Becas
    public Task<List<BecaDto>?> GetBecasAsync() => _http.GetFromJsonAsync<List<BecaDto>>("api/catalogos/becas");
    public Task<HttpResponseMessage> CrearBecaAsync(CrearBecaDto dto) => _http.PostAsJsonAsync("api/catalogos/becas", dto);
    public Task<HttpResponseMessage> ActualizarBecaAsync(int id, CrearBecaDto dto) => _http.PutAsJsonAsync($"api/catalogos/becas/{id}", dto);

    // Módulos
    public Task<List<ModuloDto>?> GetModulosAsync() => _http.GetFromJsonAsync<List<ModuloDto>>("api/catalogos/modulos");
    public Task<HttpResponseMessage> CrearModuloAsync(CrearModuloDto dto) => _http.PostAsJsonAsync("api/catalogos/modulos", dto);
    public Task<HttpResponseMessage> ActualizarModuloAsync(string id, CrearModuloDto dto) => _http.PutAsJsonAsync($"api/catalogos/modulos/{id}", dto);

    // Horarios
    public Task<List<HorarioDto>?> GetHorariosAsync() => _http.GetFromJsonAsync<List<HorarioDto>>("api/catalogos/horarios");
    public Task<HttpResponseMessage> CrearHorarioAsync(CrearHorarioDto dto) => _http.PostAsJsonAsync("api/catalogos/horarios", dto);
    public Task<HttpResponseMessage> ActualizarHorarioAsync(int id, CrearHorarioDto dto) => _http.PutAsJsonAsync($"api/catalogos/horarios/{id}", dto);

    // Libros
    public Task<List<LibroDto>?> GetLibrosAsync() => _http.GetFromJsonAsync<List<LibroDto>>("api/catalogos/libros");
    public Task<HttpResponseMessage> CrearLibroAsync(CrearLibroDto dto) => _http.PostAsJsonAsync("api/catalogos/libros", dto);
    public Task<HttpResponseMessage> ActualizarLibroAsync(int id, CrearLibroDto dto) => _http.PutAsJsonAsync($"api/catalogos/libros/{id}", dto);
}
