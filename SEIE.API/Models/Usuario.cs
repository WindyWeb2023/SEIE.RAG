namespace SEIE.API.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string NombreUser { get; set; } = string.Empty;
    public string ApellidoUser { get; set; } = string.Empty;
    public string Ci { get; set; } = string.Empty;
    public int IdFilial { get; set; }
    public int IdGrado { get; set; }
    public int IdRol { get; set; }
    public int Telefono { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    // Navigation properties
    public Filial? Filial { get; set; }
    public Grado? Grado { get; set; }
    public Rol? Rol { get; set; }
}
