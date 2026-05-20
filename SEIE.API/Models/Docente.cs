namespace SEIE.API.Models;

public class Docente
{
    public int IdDocente { get; set; }
    public string NombreDoc { get; set; } = string.Empty;
    public string ApellidoDoc { get; set; } = string.Empty;
    public int IdFilial { get; set; }
    public string Ci { get; set; } = string.Empty;
    public int Telefono { get; set; }
    public int IdGrado { get; set; }
    public int IdRol { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    // Navigation properties
    public Filial? Filial { get; set; }
    public Grado? Grado { get; set; }
    public Rol? Rol { get; set; }
    public ICollection<Curso> Cursos { get; set; } = [];
    public ICollection<Asistencia> Asistencias { get; set; } = [];
    public ICollection<Examen> Examenes { get; set; } = [];
}
