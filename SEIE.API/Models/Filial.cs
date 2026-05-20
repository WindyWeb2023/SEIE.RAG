namespace SEIE.API.Models;

public class Filial
{
    public int IdFilial { get; set; }
    public string NombreFilial { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Usuario> Usuarios { get; set; } = [];
    public ICollection<Alumno> Alumnos { get; set; } = [];
    public ICollection<Docente> Docentes { get; set; } = [];
}
