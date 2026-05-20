namespace SEIE.API.Models;

public class Libro
{
    public int IdLibro { get; set; }
    public string NombreLibro { get; set; } = string.Empty;
    public int PrecioLibro { get; set; }
    public string IdModulo { get; set; } = string.Empty;

    // Navigation properties
    public Modulo? Modulo { get; set; }
    public ICollection<Curso> Cursos { get; set; } = [];
    public ICollection<Venta> Ventas { get; set; } = [];
}
