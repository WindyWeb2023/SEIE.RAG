namespace SEIE.API.Models;

public class Asistencia
{
    public int IdClase { get; set; }
    public int IdDocente { get; set; }
    public string Fecha { get; set; } = string.Empty;
    public string Aula { get; set; } = string.Empty;
    public int IdAlumno { get; set; }
    public string? Clase1 { get; set; }
    public string? Clase2 { get; set; }
    public string? Clase3 { get; set; }
    public string? Clase4 { get; set; }
    public string? Clase5 { get; set; }
    public string? Clase6 { get; set; }
    public string? Clase7 { get; set; }
    public string? Clase8 { get; set; }
    public string? Clase9 { get; set; }
    public string? Clase10 { get; set; }
    public string? Clase11 { get; set; }
    public string? Clase12 { get; set; }
    public string? Clase13 { get; set; }
    public string? Clase14 { get; set; }
    public string? Clase15 { get; set; }

    // Navigation properties
    public Docente? Docente { get; set; }
    public Alumno? Alumno { get; set; }
}
