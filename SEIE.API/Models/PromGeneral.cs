using System.ComponentModel.DataAnnotations.Schema;

namespace SEIE.API.Models;

public class PromGeneral
{
    public int IdPromGeneral { get; set; }
    public int IdAlumno { get; set; }
    public int IdExamen { get; set; }
    public int IdPractica { get; set; }
    public decimal PromExa { get; set; }
    public decimal PromPrac { get; set; }

    [Column("prom_general")]
    public decimal PromGeneralVal { get; set; }

    public string? Observacion { get; set; }

    // Navigation properties
    public Alumno? Alumno { get; set; }
    public Examen? Examen { get; set; }
    public Practica? Practica { get; set; }
}
