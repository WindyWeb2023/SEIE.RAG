namespace SEIE.API.Models;

public class Pension
{
    public int IdPension { get; set; }
    public int IdAlumno { get; set; }
    public string? CiAlum { get; set; }
    public string? Fecha { get; set; }
    public string? Anio { get; set; }
    public string? Febrero { get; set; }
    public string? Marzo { get; set; }
    public string? Abril { get; set; }
    public string? Mayo { get; set; }
    public string? Junio { get; set; }
    public string? Julio { get; set; }
    public string? Agosto { get; set; }
    public string? Septiembre { get; set; }
    public string? Octubre { get; set; }
    public string? Noviembre { get; set; }
    public int Monto { get; set; }
    public int Cantidad { get; set; }
    public int Total { get; set; }
    public string? Usuario { get; set; }

    // Navigation properties
    public Alumno? Alumno { get; set; }
}
