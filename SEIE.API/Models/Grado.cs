namespace SEIE.API.Models;

public class Grado
{
    public int IdGrado { get; set; }
    public string NombreGrado { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Usuario> Usuarios { get; set; } = [];
    public ICollection<Alumno> Alumnos { get; set; } = [];
    public ICollection<Docente> Docentes { get; set; } = [];
}
