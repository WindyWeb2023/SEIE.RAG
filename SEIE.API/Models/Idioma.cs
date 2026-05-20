namespace SEIE.API.Models;

public class Idioma
{
    public int IdIdioma { get; set; }
    public string NombreIdioma { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Alumno> Alumnos { get; set; } = [];
}
