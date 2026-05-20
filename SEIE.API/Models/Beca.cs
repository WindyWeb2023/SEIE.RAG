namespace SEIE.API.Models;

public class Beca
{
    public int IdBeca { get; set; }
    public string NombreBeca { get; set; } = string.Empty;
    public int Descuento { get; set; }

    // Navigation properties
    public ICollection<Alumno> Alumnos { get; set; } = [];
}
