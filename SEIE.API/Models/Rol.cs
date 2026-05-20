namespace SEIE.API.Models;

public class Rol
{
    public int IdRol { get; set; }
    public string NombreRol { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Usuario> Usuarios { get; set; } = [];
    public ICollection<Alumno> Alumnos { get; set; } = [];
    public ICollection<Docente> Docentes { get; set; } = [];
}
