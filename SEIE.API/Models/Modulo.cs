namespace SEIE.API.Models;

public class Modulo
{
    public string IdModulo { get; set; } = string.Empty;
    public string NombreModulo { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Libro> Libros { get; set; } = [];
    public ICollection<Curso> Cursos { get; set; } = [];
}
