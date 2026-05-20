namespace SEIE.API.Models;

public class Alumno
{
    public int IdAlumno { get; set; }
    public string NombreAlum { get; set; } = string.Empty;
    public string ApellidoAlumn { get; set; } = string.Empty;
    public int CiAlum { get; set; }
    public int IdGrado { get; set; }
    public int Telefono { get; set; }
    public int IdFilial { get; set; }
    public int Matricula { get; set; }
    public string FechaInscripcion { get; set; } = string.Empty;
    public int? IdBeca { get; set; }
    public string Curso { get; set; } = string.Empty;
    public int IdIdioma { get; set; }
    public int IdRol { get; set; }

    // Navigation properties
    public Grado? Grado { get; set; }
    public Filial? Filial { get; set; }
    public Beca? Beca { get; set; }
    public Idioma? Idioma { get; set; }
    public Rol? Rol { get; set; }
    public ICollection<CurAlum> Inscripciones { get; set; } = [];
    public ICollection<Asistencia> Asistencias { get; set; } = [];
    public ICollection<Practica> Practicas { get; set; } = [];
    public ICollection<Examen> Examenes { get; set; } = [];
    public ICollection<PromGeneral> PromediosGenerales { get; set; } = [];
    public ICollection<Pension> Pensiones { get; set; } = [];
    public ICollection<Venta> Ventas { get; set; } = [];
}
