using System.ComponentModel.DataAnnotations.Schema;

namespace SEIE.API.Models;

public class Curso
{
    public int IdAula { get; set; }
    public int IdDocente { get; set; }
    public string IdModulo { get; set; } = string.Empty;
    public int IdLibro { get; set; }
    public int IdHorario { get; set; }

    [Column("curso")]
    public string NombreCurso { get; set; } = string.Empty;

    public string Aula { get; set; } = string.Empty;
    public string FechaIni { get; set; } = string.Empty;
    public string FechaFin { get; set; } = string.Empty;
    public int Capacidad { get; set; }

    // Navigation properties
    public Docente? Docente { get; set; }
    public Modulo? Modulo { get; set; }
    public Libro? Libro { get; set; }
    public Horario? Horario { get; set; }
    public ICollection<CurAlum> Inscripciones { get; set; } = [];
}
