namespace SEIE.API.Models;

public class Practica
{
    public int IdPractica { get; set; }
    public int IdAlumno { get; set; }
    public string Aula { get; set; } = string.Empty;
    public decimal NotaPrac1 { get; set; }
    public decimal NotaPrac2 { get; set; }
    public decimal NotaPrac3 { get; set; }
    public decimal NotaPrac4 { get; set; }
    public decimal Promedio { get; set; }
    public decimal Ponderado { get; set; }

    // Navigation properties
    public Alumno? Alumno { get; set; }
    public ICollection<PromGeneral> PromediosGenerales { get; set; } = [];
}
