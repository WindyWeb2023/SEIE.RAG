using Microsoft.EntityFrameworkCore;
using SEIE.API.Models;

namespace SEIE.API.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Rol> Roles { get; set; }
    public DbSet<Filial> Filiales { get; set; }
    public DbSet<Idioma> Idiomas { get; set; }
    public DbSet<Beca> Becas { get; set; }
    public DbSet<Grado> Grados { get; set; }
    public DbSet<Modulo> Modulos { get; set; }
    public DbSet<Horario> Horarios { get; set; }
    public DbSet<Libro> Libros { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Alumno> Alumnos { get; set; }
    public DbSet<Docente> Docentes { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<CurAlum> CurAlums { get; set; }
    public DbSet<Asistencia> Asistencias { get; set; }
    public DbSet<Practica> Practicas { get; set; }
    public DbSet<Examen> Examenes { get; set; }
    public DbSet<PromGeneral> PromediosGenerales { get; set; }
    public DbSet<Pension> Pensiones { get; set; }
    public DbSet<Venta> Ventas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Tabla ROL ──────────────────────────────────────────────────────
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.ToTable("ROL");
            entity.HasKey(e => e.IdRol);
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.NombreRol).HasColumnName("nombre_rol").HasMaxLength(100);
        });

        // ── Tabla FILIAL ───────────────────────────────────────────────────
        modelBuilder.Entity<Filial>(entity =>
        {
            entity.ToTable("FILIAL");
            entity.HasKey(e => e.IdFilial);
            entity.Property(e => e.IdFilial).HasColumnName("id_filial");
            entity.Property(e => e.NombreFilial).HasColumnName("nombre_filial").HasMaxLength(100);
        });

        // ── Tabla IDIOMA ───────────────────────────────────────────────────
        modelBuilder.Entity<Idioma>(entity =>
        {
            entity.ToTable("IDIOMA");
            entity.HasKey(e => e.IdIdioma);
            entity.Property(e => e.IdIdioma).HasColumnName("id_idioma");
            entity.Property(e => e.NombreIdioma).HasColumnName("nombre_idioma").HasMaxLength(100);
        });

        // ── Tabla BECA ─────────────────────────────────────────────────────
        modelBuilder.Entity<Beca>(entity =>
        {
            entity.ToTable("BECA");
            entity.HasKey(e => e.IdBeca);
            entity.Property(e => e.IdBeca).HasColumnName("id_beca");
            entity.Property(e => e.NombreBeca).HasColumnName("nombre_beca").HasMaxLength(100);
            entity.Property(e => e.Descuento).HasColumnName("descuento");
        });

        // ── Tabla GRADO ────────────────────────────────────────────────────
        modelBuilder.Entity<Grado>(entity =>
        {
            entity.ToTable("GRADO");
            entity.HasKey(e => e.IdGrado);
            entity.Property(e => e.IdGrado).HasColumnName("id_grado");
            entity.Property(e => e.NombreGrado).HasColumnName("nombre_grado").HasMaxLength(100);
        });

        // ── Tabla MODULO ───────────────────────────────────────────────────
        modelBuilder.Entity<Modulo>(entity =>
        {
            entity.ToTable("MODULO");
            entity.HasKey(e => e.IdModulo);
            entity.Property(e => e.IdModulo).HasColumnName("id_modulo").HasMaxLength(50);
            entity.Property(e => e.NombreModulo).HasColumnName("nombre_modulo").HasMaxLength(100);
        });

        // ── Tabla HORARIO ──────────────────────────────────────────────────
        modelBuilder.Entity<Horario>(entity =>
        {
            entity.ToTable("HORARIO");
            entity.HasKey(e => e.IdHorario);
            entity.Property(e => e.IdHorario).HasColumnName("id_horario");
            entity.Property(e => e.Turno).HasColumnName("turno").HasMaxLength(50);
            entity.Property(e => e.Hora).HasColumnName("hora").HasMaxLength(20);
        });

        // ── Tabla LIBRO ────────────────────────────────────────────────────
        modelBuilder.Entity<Libro>(entity =>
        {
            entity.ToTable("LIBRO");
            entity.HasKey(e => e.IdLibro);
            entity.Property(e => e.IdLibro).HasColumnName("id_libro");
            entity.Property(e => e.NombreLibro).HasColumnName("nombre_libro").HasMaxLength(200);
            entity.Property(e => e.PrecioLibro).HasColumnName("preciolibro");
            entity.Property(e => e.IdModulo).HasColumnName("id_modulo").HasMaxLength(50);

            entity.HasOne(e => e.Modulo)
                  .WithMany(m => m.Libros)
                  .HasForeignKey(e => e.IdModulo);
        });

        // ── Tabla USUARIO ──────────────────────────────────────────────────
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("USUARIO");
            entity.HasKey(e => e.IdUsuario);
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.NombreUser).HasColumnName("nombre_user").HasMaxLength(100);
            entity.Property(e => e.ApellidoUser).HasColumnName("apellido_user").HasMaxLength(100);
            entity.Property(e => e.Ci).HasColumnName("ci").HasMaxLength(20);
            entity.Property(e => e.IdFilial).HasColumnName("id_filial");
            entity.Property(e => e.IdGrado).HasColumnName("id_grado");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Telefono).HasColumnName("telefono");
            entity.Property(e => e.Login).HasColumnName("login").HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255);

            entity.HasOne(e => e.Filial).WithMany(f => f.Usuarios).HasForeignKey(e => e.IdFilial);
            entity.HasOne(e => e.Grado).WithMany(g => g.Usuarios).HasForeignKey(e => e.IdGrado);
            entity.HasOne(e => e.Rol).WithMany(r => r.Usuarios).HasForeignKey(e => e.IdRol);
        });

        // ── Tabla ALUMNO ───────────────────────────────────────────────────
        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.ToTable("ALUMNO");
            entity.HasKey(e => e.IdAlumno);
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.NombreAlum).HasColumnName("nombre_alum").HasMaxLength(100);
            entity.Property(e => e.ApellidoAlumn).HasColumnName("apellido_alumn").HasMaxLength(100);
            entity.Property(e => e.CiAlum).HasColumnName("ci_alum");
            entity.Property(e => e.IdGrado).HasColumnName("id_grado");
            entity.Property(e => e.Telefono).HasColumnName("telefono");
            entity.Property(e => e.IdFilial).HasColumnName("id_filial");
            entity.Property(e => e.Matricula).HasColumnName("matricula");
            entity.Property(e => e.FechaInscripcion).HasColumnName("fecha_inscripcion").HasMaxLength(50);
            entity.Property(e => e.IdBeca).HasColumnName("id_beca");
            entity.Property(e => e.Curso).HasColumnName("Curso").HasMaxLength(100);
            entity.Property(e => e.IdIdioma).HasColumnName("id_idioma");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");

            entity.HasOne(e => e.Grado).WithMany(g => g.Alumnos).HasForeignKey(e => e.IdGrado);
            entity.HasOne(e => e.Filial).WithMany(f => f.Alumnos).HasForeignKey(e => e.IdFilial);
            entity.HasOne(e => e.Beca).WithMany(b => b.Alumnos).HasForeignKey(e => e.IdBeca).IsRequired(false);
            entity.HasOne(e => e.Idioma).WithMany(i => i.Alumnos).HasForeignKey(e => e.IdIdioma);
            entity.HasOne(e => e.Rol).WithMany(r => r.Alumnos).HasForeignKey(e => e.IdRol);
        });

        // ── Tabla DOCENTE ──────────────────────────────────────────────────
        modelBuilder.Entity<Docente>(entity =>
        {
            entity.ToTable("DOCENTE");
            entity.HasKey(e => e.IdDocente);
            entity.Property(e => e.IdDocente).HasColumnName("id_docente");
            entity.Property(e => e.NombreDoc).HasColumnName("nombre_doc").HasMaxLength(100);
            entity.Property(e => e.ApellidoDoc).HasColumnName("apellido_doc").HasMaxLength(100);
            entity.Property(e => e.IdFilial).HasColumnName("id_filial");
            entity.Property(e => e.Ci).HasColumnName("ci").HasMaxLength(20);
            entity.Property(e => e.Telefono).HasColumnName("telefono");
            entity.Property(e => e.IdGrado).HasColumnName("id_grado");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Login).HasColumnName("login").HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255);

            entity.HasOne(e => e.Filial).WithMany(f => f.Docentes).HasForeignKey(e => e.IdFilial);
            entity.HasOne(e => e.Grado).WithMany(g => g.Docentes).HasForeignKey(e => e.IdGrado);
            entity.HasOne(e => e.Rol).WithMany(r => r.Docentes).HasForeignKey(e => e.IdRol);
        });

        // ── Tabla CURSO ────────────────────────────────────────────────────
        modelBuilder.Entity<Curso>(entity =>
        {
            entity.ToTable("CURSO");
            entity.HasKey(e => e.IdAula);
            entity.Property(e => e.IdAula).HasColumnName("id_aula");
            entity.Property(e => e.IdDocente).HasColumnName("id_docente");
            entity.Property(e => e.IdModulo).HasColumnName("id_modulo").HasMaxLength(50);
            entity.Property(e => e.IdLibro).HasColumnName("id_libro");
            entity.Property(e => e.IdHorario).HasColumnName("id_horario");
            entity.Property(e => e.NombreCurso).HasColumnName("curso").HasMaxLength(200);
            entity.Property(e => e.Aula).HasColumnName("aula").HasMaxLength(50);
            entity.Property(e => e.FechaIni).HasColumnName("fecha_ini").HasMaxLength(50);
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin").HasMaxLength(50);
            entity.Property(e => e.Capacidad).HasColumnName("capacidad");

            entity.HasOne(e => e.Docente).WithMany(d => d.Cursos).HasForeignKey(e => e.IdDocente);
            entity.HasOne(e => e.Modulo).WithMany(m => m.Cursos).HasForeignKey(e => e.IdModulo);
            entity.HasOne(e => e.Libro).WithMany(l => l.Cursos).HasForeignKey(e => e.IdLibro);
            entity.HasOne(e => e.Horario).WithMany(h => h.Cursos).HasForeignKey(e => e.IdHorario);
        });

        // ── Tabla CURALUM ──────────────────────────────────────────────────
        modelBuilder.Entity<CurAlum>(entity =>
        {
            entity.ToTable("CURALUM");
            entity.HasKey(e => e.IdCurAlum);
            entity.Property(e => e.IdCurAlum).HasColumnName("id_curalum");
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.IdAula).HasColumnName("id_aula");
            entity.Property(e => e.Contador).HasColumnName("contador");

            entity.HasOne(e => e.Alumno).WithMany(a => a.Inscripciones).HasForeignKey(e => e.IdAlumno);
            entity.HasOne(e => e.Curso).WithMany(c => c.Inscripciones).HasForeignKey(e => e.IdAula);
        });

        // ── Tabla ASISTENCIA ───────────────────────────────────────────────
        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.ToTable("ASISTENCIA");
            entity.HasKey(e => e.IdClase);
            entity.Property(e => e.IdClase).HasColumnName("id_clase");
            entity.Property(e => e.IdDocente).HasColumnName("id_docente");
            entity.Property(e => e.Fecha).HasColumnName("fecha").HasMaxLength(50);
            entity.Property(e => e.Aula).HasColumnName("aula").HasMaxLength(50);
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.Clase1).HasColumnName("clase1").HasMaxLength(20);
            entity.Property(e => e.Clase2).HasColumnName("clase2").HasMaxLength(20);
            entity.Property(e => e.Clase3).HasColumnName("clase3").HasMaxLength(20);
            entity.Property(e => e.Clase4).HasColumnName("clase4").HasMaxLength(20);
            entity.Property(e => e.Clase5).HasColumnName("clase5").HasMaxLength(20);
            entity.Property(e => e.Clase6).HasColumnName("clase6").HasMaxLength(20);
            entity.Property(e => e.Clase7).HasColumnName("clase7").HasMaxLength(20);
            entity.Property(e => e.Clase8).HasColumnName("clase8").HasMaxLength(20);
            entity.Property(e => e.Clase9).HasColumnName("clase9").HasMaxLength(20);
            entity.Property(e => e.Clase10).HasColumnName("clase10").HasMaxLength(20);
            entity.Property(e => e.Clase11).HasColumnName("clase11").HasMaxLength(20);
            entity.Property(e => e.Clase12).HasColumnName("clase12").HasMaxLength(20);
            entity.Property(e => e.Clase13).HasColumnName("clase13").HasMaxLength(20);
            entity.Property(e => e.Clase14).HasColumnName("clase14").HasMaxLength(20);
            entity.Property(e => e.Clase15).HasColumnName("clase15").HasMaxLength(20);

            entity.HasOne(e => e.Docente)
                  .WithMany(d => d.Asistencias)
                  .HasForeignKey(e => e.IdDocente)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Alumno)
                  .WithMany(a => a.Asistencias)
                  .HasForeignKey(e => e.IdAlumno)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Tabla PRACTICA ─────────────────────────────────────────────────
        modelBuilder.Entity<Practica>(entity =>
        {
            entity.ToTable("PRACTICA");
            entity.HasKey(e => e.IdPractica);
            entity.Property(e => e.IdPractica).HasColumnName("id_practica");
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.Aula).HasColumnName("aula").HasMaxLength(50);
            entity.Property(e => e.NotaPrac1).HasColumnName("nota_prac1").HasColumnType("real");
            entity.Property(e => e.NotaPrac2).HasColumnName("nota_prac2").HasColumnType("real");
            entity.Property(e => e.NotaPrac3).HasColumnName("nota_prac3").HasColumnType("real");
            entity.Property(e => e.NotaPrac4).HasColumnName("nota_prac4").HasColumnType("real");
            entity.Property(e => e.Promedio).HasColumnName("promedio").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Ponderado).HasColumnName("ponderado").HasColumnType("decimal(10,2)");

            entity.HasOne(e => e.Alumno).WithMany(a => a.Practicas).HasForeignKey(e => e.IdAlumno);
        });

        // ── Tabla EXAMEN ───────────────────────────────────────────────────
        modelBuilder.Entity<Examen>(entity =>
        {
            entity.ToTable("EXAMEN");
            entity.HasKey(e => e.IdExamen);
            entity.Property(e => e.IdExamen).HasColumnName("id_examen");
            entity.Property(e => e.IdDocente).HasColumnName("id_docente");
            entity.Property(e => e.Fecha).HasColumnName("fecha").HasMaxLength(50);
            entity.Property(e => e.Aula).HasColumnName("aula").HasMaxLength(50);
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.NotaLibro).HasColumnName("notalibro").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Ponderado).HasColumnName("ponderado").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Promedio).HasColumnName("promedio").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Observacion).HasColumnName("observacion").HasMaxLength(50);

            entity.HasOne(e => e.Docente).WithMany(d => d.Examenes).HasForeignKey(e => e.IdDocente);
            entity.HasOne(e => e.Alumno).WithMany(a => a.Examenes).HasForeignKey(e => e.IdAlumno);
        });

        // ── Tabla PROM_GENERAL ─────────────────────────────────────────────
        modelBuilder.Entity<PromGeneral>(entity =>
        {
            entity.ToTable("PROM_GENERAL");
            entity.HasKey(e => e.IdPromGeneral);
            entity.Property(e => e.IdPromGeneral).HasColumnName("id_promgeneral");
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.IdExamen).HasColumnName("id_examen");
            entity.Property(e => e.IdPractica).HasColumnName("id_practica");
            entity.Property(e => e.PromExa).HasColumnName("prom_exa").HasColumnType("decimal(10,2)");
            entity.Property(e => e.PromPrac).HasColumnName("prom_prac").HasColumnType("decimal(10,2)");
            entity.Property(e => e.PromGeneralVal).HasColumnName("prom_general").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Observacion).HasColumnName("observacion").HasMaxLength(50);

            entity.HasOne(e => e.Alumno).WithMany(a => a.PromediosGenerales).HasForeignKey(e => e.IdAlumno);
            entity.HasOne(e => e.Examen).WithOne(e => e.PromGeneral).HasForeignKey<PromGeneral>(e => e.IdExamen);
            entity.HasOne(e => e.Practica).WithMany(p => p.PromediosGenerales).HasForeignKey(e => e.IdPractica);
        });

        // ── Tabla PENSION ──────────────────────────────────────────────────
        modelBuilder.Entity<Pension>(entity =>
        {
            entity.ToTable("PENSION");
            entity.HasKey(e => e.IdPension);
            entity.Property(e => e.IdPension).HasColumnName("id_pension");
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.CiAlum).HasColumnName("ci_alum").HasMaxLength(20);
            entity.Property(e => e.Fecha).HasColumnName("fecha").HasMaxLength(50);
            entity.Property(e => e.Anio).HasColumnName("anio").HasMaxLength(10);
            entity.Property(e => e.Febrero).HasColumnName("febrero").HasMaxLength(20);
            entity.Property(e => e.Marzo).HasColumnName("marzo").HasMaxLength(20);
            entity.Property(e => e.Abril).HasColumnName("abril").HasMaxLength(20);
            entity.Property(e => e.Mayo).HasColumnName("mayo").HasMaxLength(20);
            entity.Property(e => e.Junio).HasColumnName("junio").HasMaxLength(20);
            entity.Property(e => e.Julio).HasColumnName("julio").HasMaxLength(20);
            entity.Property(e => e.Agosto).HasColumnName("agosto").HasMaxLength(20);
            entity.Property(e => e.Septiembre).HasColumnName("septiembre").HasMaxLength(20);
            entity.Property(e => e.Octubre).HasColumnName("octubre").HasMaxLength(20);
            entity.Property(e => e.Noviembre).HasColumnName("noviembre").HasMaxLength(20);
            entity.Property(e => e.Monto).HasColumnName("monto");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Total).HasColumnName("total");
            entity.Property(e => e.Usuario).HasColumnName("usuario").HasMaxLength(100);

            entity.HasOne(e => e.Alumno).WithMany(a => a.Pensiones).HasForeignKey(e => e.IdAlumno);
        });

        // ── Tabla VENTA ────────────────────────────────────────────────────
        modelBuilder.Entity<Venta>(entity =>
        {
            entity.ToTable("VENTA");
            entity.HasKey(e => e.IdVenta);
            entity.Property(e => e.IdVenta).HasColumnName("id_venta");
            entity.Property(e => e.UsuarioRegistra).HasColumnName("Usuario").HasMaxLength(100);
            entity.Property(e => e.IdAlumno).HasColumnName("id_alumno");
            entity.Property(e => e.IdLibro).HasColumnName("id_libro");
            entity.Property(e => e.Fecha).HasColumnName("Fecha").HasMaxLength(50);
            entity.Property(e => e.Anio).HasColumnName("anio").HasMaxLength(10);
            entity.Property(e => e.Precio).HasColumnName("Precio");
            entity.Property(e => e.Cantidad).HasColumnName("Cantidad");
            entity.Property(e => e.Total).HasColumnName("Total");

            entity.HasOne(e => e.Alumno).WithMany(a => a.Ventas).HasForeignKey(e => e.IdAlumno);
            entity.HasOne(e => e.Libro).WithMany(l => l.Ventas).HasForeignKey(e => e.IdLibro);
        });
    }
}
