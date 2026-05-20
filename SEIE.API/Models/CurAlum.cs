namespace SEIE.API.Models;

public class CurAlum
{
    public int IdCurAlum { get; set; }
    public int IdAlumno { get; set; }
    public int IdAula { get; set; }
    public int Contador { get; set; }

    // Navigation properties
    public Alumno? Alumno { get; set; }
    public Curso? Curso { get; set; }
}
