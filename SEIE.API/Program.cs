using System.Text;
using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SEIE.API.Data;
using SEIE.API.Middleware;
using SEIE.API.Models;
using SEIE.API.Repositories;
using SEIE.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ── DbContext ──────────────────────────────────────────────────────────────
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── JWT Authentication ─────────────────────────────────────────────────────
var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSection["SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey no configurada.");
var issuer = jwtSection["Issuer"];
var audience = jwtSection["Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

// ── Authorization — políticas por rol ─────────────────────────────────────
// IDs reales en BD (seed): Alumno=1, Administrador=2, Secretaria=3, Cajero=4, Académico=5
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrador", policy =>
        policy.RequireClaim("idRol", "2"));

    options.AddPolicy("Secretaria", policy =>
        policy.RequireClaim("idRol", "3"));

    options.AddPolicy("Cajero", policy =>
        policy.RequireClaim("idRol", "4"));

    options.AddPolicy("Academico", policy =>
        policy.RequireClaim("idRol", "5"));

    options.AddPolicy("Alumno", policy =>
        policy.RequireClaim("idRol", "1"));

    options.AddPolicy("AdminOSecretaria", policy =>
        policy.RequireClaim("idRol", "2", "3"));

    options.AddPolicy("AdminSecretariaOAcademico", policy =>
        policy.RequireClaim("idRol", "2", "3", "5"));

    options.AddPolicy("AdminAcademicoODocente", policy =>
        policy.RequireClaim("idRol", "2", "5"));

    options.AddPolicy("AdminOCajero", policy =>
        policy.RequireClaim("idRol", "2", "4"));

    options.AddPolicy("AdminOAcademico", policy =>
        policy.RequireClaim("idRol", "2", "5"));
});

// ── CORS permisivo para desarrollo ────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ── Services ───────────────────────────────────────────────────────────────
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICatalogoRepository, CatalogoRepository>();
builder.Services.AddScoped<ICatalogosService, CatalogosService>();
builder.Services.AddScoped<IAlumnoRepository, AlumnoRepository>();
builder.Services.AddScoped<IAlumnosService, AlumnosService>();
builder.Services.AddScoped<IDocenteRepository, DocenteRepository>();
builder.Services.AddScoped<IDocentesService, DocentesService>();
builder.Services.AddScoped<ICursoRepository, CursoRepository>();
builder.Services.AddScoped<ICursosService, CursosService>();
builder.Services.AddScoped<IInscripcionRepository, InscripcionRepository>();
builder.Services.AddScoped<IInscripcionesService, InscripcionesService>();
builder.Services.AddScoped<IAsistenciaRepository, AsistenciaRepository>();
builder.Services.AddScoped<IAsistenciaService, AsistenciaService>();
builder.Services.AddScoped<IPracticaRepository, PracticaRepository>();
builder.Services.AddScoped<IExamenRepository, ExamenRepository>();
builder.Services.AddScoped<IPromGeneralRepository, PromGeneralRepository>();
builder.Services.AddScoped<ICalificacionesService, CalificacionesService>();
builder.Services.AddScoped<IPensionRepository, PensionRepository>();
builder.Services.AddScoped<IPensionesService, PensionesService>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IVentasService, VentasService>();
builder.Services.AddScoped<IReportesService, ReportesService>();
// CHATBOT DESHABILITADO - Implementar en versión futura
// builder.Services.AddScoped<IChatbotService, ChatbotService>();

// ── Controllers y OpenAPI ──────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi();

WebApplication app;
try
{
    app = builder.Build();
}
catch (ReflectionTypeLoadException ex)
{
    Console.WriteLine("ReflectionTypeLoadException while building app: " + ex.Message);
    foreach (var loaderEx in ex.LoaderExceptions ?? Array.Empty<Exception>())
    {
        Console.WriteLine(" - LoaderException: " + loaderEx.GetType().FullName + ": " + loaderEx.Message);
        if (loaderEx is ReflectionTypeLoadException rtl)
        {
            foreach (var inner in rtl.LoaderExceptions ?? Array.Empty<Exception>())
                Console.WriteLine("   - Inner LoaderException: " + inner.Message);
        }
    }
    throw;
}

// ── Seed de datos iniciales ────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    db.Database.Migrate(); // Asegurar que las migraciones estén aplicadas

    // Seed Filial si no existe
    try
    {
        if (!db.Filiales.Any())
        {
            db.Filiales.Add(new Filial { NombreFilial = "Filial Central" });
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error seeding Filial: {ex.Message}");
    }

    // Seed Grado si no existe
    try
    {
        if (!db.Grados.Any())
        {
            db.Grados.Add(new Grado { NombreGrado = "Grado 1" });
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error seeding Grado: {ex.Message}");
    }

    // Seed Roles si no existen
    try
    {
        if (!db.Roles.Any())
        {
            db.Roles.AddRange(
                new Rol { NombreRol = "Alumno" },
                new Rol { NombreRol = "Administrador" },
                new Rol { NombreRol = "Secretaria" },
                new Rol { NombreRol = "Cajero" },
                new Rol { NombreRol = "Académico" },
                new Rol { NombreRol = "Docente" }
            );
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error seeding Roles: {ex.Message}");
    }

    // Seed Usuarios si no existen
    try
    {
        if (!db.Usuarios.Any())
        {
            // Obtener IDs de roles después de que se hayan creado
            var rolAdmin = db.Roles.FirstOrDefault(r => r.NombreRol == "Administrador")?.IdRol ?? 0;
            var rolSecretaria = db.Roles.FirstOrDefault(r => r.NombreRol == "Secretaria")?.IdRol ?? 0;
            var rolCajero = db.Roles.FirstOrDefault(r => r.NombreRol == "Cajero")?.IdRol ?? 0;
            var rolAcademico = db.Roles.FirstOrDefault(r => r.NombreRol == "Académico")?.IdRol ?? 0;
            var rolAlumno = db.Roles.FirstOrDefault(r => r.NombreRol == "Alumno")?.IdRol ?? 0;

            var filialId = db.Filiales.First().IdFilial;
            var gradoId = db.Grados.First().IdGrado;

            db.Usuarios.AddRange(
                new Usuario
                {
                    NombreUser = "Admin",
                    ApellidoUser = "Sistema",
                    Ci = "00000001",
                    IdFilial = filialId,
                    IdGrado = gradoId,
                    IdRol = rolAdmin,
                    Telefono = 0,
                    Login = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
                },
                new Usuario
                {
                    NombreUser = "Secretaria",
                    ApellidoUser = "Sistema",
                    Ci = "00000002",
                    IdFilial = filialId,
                    IdGrado = gradoId,
                    IdRol = rolSecretaria,
                    Telefono = 0,
                    Login = "secretaria",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("sec123")
                },
                new Usuario
                {
                    NombreUser = "Cajero",
                    ApellidoUser = "Sistema",
                    Ci = "00000003",
                    IdFilial = filialId,
                    IdGrado = gradoId,
                    IdRol = rolCajero,
                    Telefono = 0,
                    Login = "cajero",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("caj123")
                },
                new Usuario
                {
                    NombreUser = "Academico",
                    ApellidoUser = "Sistema",
                    Ci = "00000004",
                    IdFilial = filialId,
                    IdGrado = gradoId,
                    IdRol = rolAcademico,
                    Telefono = 0,
                    Login = "academico",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("aca123")
                },
                new Usuario
                {
                    NombreUser = "Alumno",
                    ApellidoUser = "Sistema",
                    Ci = "00000005",
                    IdFilial = filialId,
                    IdGrado = gradoId,
                    IdRol = rolAlumno,
                    Telefono = 0,
                    Login = "alumno",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("alu123")
                }
            );
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error seeding Usuarios: {ex.Message}");
    }
}

// ── Middleware de excepciones (primero en el pipeline) ─────────────────────
app.UseMiddleware<ExceptionHandlerMiddleware>();

// ── OpenAPI (solo en desarrollo) ───────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Required for WebApplicationFactory in tests
public partial class Program { }
