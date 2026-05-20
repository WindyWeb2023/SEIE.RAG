using System.ComponentModel.DataAnnotations.Schema;

namespace SEIE.API.Models;

public class Venta
{
    public int IdVenta { get; set; }

    [Column("Usuario")]
    public string UsuarioRegistra { get; set; } = string.Empty;

    public int IdAlumno { get; set; }
    public int IdLibro { get; set; }
    public string? Fecha { get; set; }
    public string? Anio { get; set; }
    public int Precio { get; set; }
    public int Cantidad { get; set; }
    public int Total { get; set; }

    // Navigation properties
    public Alumno? Alumno { get; set; }
    public Libro? Libro { get; set; }
}
