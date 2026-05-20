namespace SEIE.API.Models;

public class Horario
{
    public int IdHorario { get; set; }
    public string Turno { get; set; } = string.Empty;
    public string Hora { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Curso> Cursos { get; set; } = [];
}
