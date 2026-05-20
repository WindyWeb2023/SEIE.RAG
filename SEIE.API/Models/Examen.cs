namespace SEIE.API.Models;

public class Examen
{
    public int IdExamen { get; set; }
    public int IdDocente { get; set; }
    public string Fecha { get; set; } = string.Empty;
    public string Aula { get; set; } = string.Empty;
    public int IdAlumno { get; set; }
    public decimal NotaLibro { get; set; }
    public decimal Ponderado { get; set; }
    public decimal Promedio { get; set; }
    public string? Observacion { get; set; }

    // Navigation properties
    public Docente? Docente { get; set; }
    public Alumno? Alumno { get; set; }
    public PromGeneral? PromGeneral { get; set; }
}
