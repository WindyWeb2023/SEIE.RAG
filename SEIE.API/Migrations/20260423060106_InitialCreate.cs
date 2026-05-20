using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEIE.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BECA",
                columns: table => new
                {
                    id_beca = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_beca = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    descuento = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BECA", x => x.id_beca);
                });

            migrationBuilder.CreateTable(
                name: "FILIAL",
                columns: table => new
                {
                    id_filial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_filial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FILIAL", x => x.id_filial);
                });

            migrationBuilder.CreateTable(
                name: "GRADO",
                columns: table => new
                {
                    id_grado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_grado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRADO", x => x.id_grado);
                });

            migrationBuilder.CreateTable(
                name: "HORARIO",
                columns: table => new
                {
                    id_horario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    turno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    hora = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HORARIO", x => x.id_horario);
                });

            migrationBuilder.CreateTable(
                name: "IDIOMA",
                columns: table => new
                {
                    id_idioma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_idioma = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IDIOMA", x => x.id_idioma);
                });

            migrationBuilder.CreateTable(
                name: "MODULO",
                columns: table => new
                {
                    id_modulo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    nombre_modulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODULO", x => x.id_modulo);
                });

            migrationBuilder.CreateTable(
                name: "ROL",
                columns: table => new
                {
                    id_rol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_rol = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ROL", x => x.id_rol);
                });

            migrationBuilder.CreateTable(
                name: "LIBRO",
                columns: table => new
                {
                    id_libro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_libro = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    preciolibro = table.Column<int>(type: "int", nullable: false),
                    id_modulo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LIBRO", x => x.id_libro);
                    table.ForeignKey(
                        name: "FK_LIBRO_MODULO_id_modulo",
                        column: x => x.id_modulo,
                        principalTable: "MODULO",
                        principalColumn: "id_modulo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ALUMNO",
                columns: table => new
                {
                    id_alumno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_alum = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    apellido_alumn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ci_alum = table.Column<int>(type: "int", nullable: false),
                    id_grado = table.Column<int>(type: "int", nullable: false),
                    telefono = table.Column<int>(type: "int", nullable: false),
                    id_filial = table.Column<int>(type: "int", nullable: false),
                    matricula = table.Column<int>(type: "int", nullable: false),
                    fecha_inscripcion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    id_beca = table.Column<int>(type: "int", nullable: false),
                    Curso = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    id_idioma = table.Column<int>(type: "int", nullable: false),
                    id_rol = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALUMNO", x => x.id_alumno);
                    table.ForeignKey(
                        name: "FK_ALUMNO_BECA_id_beca",
                        column: x => x.id_beca,
                        principalTable: "BECA",
                        principalColumn: "id_beca",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ALUMNO_FILIAL_id_filial",
                        column: x => x.id_filial,
                        principalTable: "FILIAL",
                        principalColumn: "id_filial",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ALUMNO_GRADO_id_grado",
                        column: x => x.id_grado,
                        principalTable: "GRADO",
                        principalColumn: "id_grado",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ALUMNO_IDIOMA_id_idioma",
                        column: x => x.id_idioma,
                        principalTable: "IDIOMA",
                        principalColumn: "id_idioma",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ALUMNO_ROL_id_rol",
                        column: x => x.id_rol,
                        principalTable: "ROL",
                        principalColumn: "id_rol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DOCENTE",
                columns: table => new
                {
                    id_docente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_doc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    apellido_doc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    id_filial = table.Column<int>(type: "int", nullable: false),
                    ci = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    telefono = table.Column<int>(type: "int", nullable: false),
                    id_grado = table.Column<int>(type: "int", nullable: false),
                    id_rol = table.Column<int>(type: "int", nullable: false),
                    login = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    password_hash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DOCENTE", x => x.id_docente);
                    table.ForeignKey(
                        name: "FK_DOCENTE_FILIAL_id_filial",
                        column: x => x.id_filial,
                        principalTable: "FILIAL",
                        principalColumn: "id_filial",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DOCENTE_GRADO_id_grado",
                        column: x => x.id_grado,
                        principalTable: "GRADO",
                        principalColumn: "id_grado",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DOCENTE_ROL_id_rol",
                        column: x => x.id_rol,
                        principalTable: "ROL",
                        principalColumn: "id_rol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USUARIO",
                columns: table => new
                {
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_user = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    apellido_user = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ci = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    id_filial = table.Column<int>(type: "int", nullable: false),
                    id_grado = table.Column<int>(type: "int", nullable: false),
                    id_rol = table.Column<int>(type: "int", nullable: false),
                    telefono = table.Column<int>(type: "int", nullable: false),
                    login = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    password_hash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIO", x => x.id_usuario);
                    table.ForeignKey(
                        name: "FK_USUARIO_FILIAL_id_filial",
                        column: x => x.id_filial,
                        principalTable: "FILIAL",
                        principalColumn: "id_filial",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_USUARIO_GRADO_id_grado",
                        column: x => x.id_grado,
                        principalTable: "GRADO",
                        principalColumn: "id_grado",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_USUARIO_ROL_id_rol",
                        column: x => x.id_rol,
                        principalTable: "ROL",
                        principalColumn: "id_rol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PENSION",
                columns: table => new
                {
                    id_pension = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_alumno = table.Column<int>(type: "int", nullable: false),
                    ci_alum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    fecha = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    anio = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    febrero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    marzo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    abril = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    mayo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    junio = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    julio = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    agosto = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    septiembre = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    octubre = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    noviembre = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    monto = table.Column<int>(type: "int", nullable: false),
                    cantidad = table.Column<int>(type: "int", nullable: false),
                    total = table.Column<int>(type: "int", nullable: false),
                    usuario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PENSION", x => x.id_pension);
                    table.ForeignKey(
                        name: "FK_PENSION_ALUMNO_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "ALUMNO",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PRACTICA",
                columns: table => new
                {
                    id_practica = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_alumno = table.Column<int>(type: "int", nullable: false),
                    aula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    nota_prac1 = table.Column<float>(type: "real", nullable: false),
                    nota_prac2 = table.Column<float>(type: "real", nullable: false),
                    nota_prac3 = table.Column<float>(type: "real", nullable: false),
                    nota_prac4 = table.Column<float>(type: "real", nullable: false),
                    promedio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ponderado = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PRACTICA", x => x.id_practica);
                    table.ForeignKey(
                        name: "FK_PRACTICA_ALUMNO_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "ALUMNO",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VENTA",
                columns: table => new
                {
                    id_venta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Usuario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    id_alumno = table.Column<int>(type: "int", nullable: false),
                    id_libro = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    anio = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Precio = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Total = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VENTA", x => x.id_venta);
                    table.ForeignKey(
                        name: "FK_VENTA_ALUMNO_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "ALUMNO",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VENTA_LIBRO_id_libro",
                        column: x => x.id_libro,
                        principalTable: "LIBRO",
                        principalColumn: "id_libro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ASISTENCIA",
                columns: table => new
                {
                    id_clase = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_docente = table.Column<int>(type: "int", nullable: false),
                    fecha = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    aula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    id_alumno = table.Column<int>(type: "int", nullable: false),
                    clase1 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase3 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase4 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase5 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase6 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase7 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase8 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase9 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase10 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase11 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase12 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase13 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase14 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    clase15 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASISTENCIA", x => x.id_clase);
                    table.ForeignKey(
                        name: "FK_ASISTENCIA_ALUMNO_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "ALUMNO",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ASISTENCIA_DOCENTE_id_docente",
                        column: x => x.id_docente,
                        principalTable: "DOCENTE",
                        principalColumn: "id_docente",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "CURSO",
                columns: table => new
                {
                    id_aula = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_docente = table.Column<int>(type: "int", nullable: false),
                    id_modulo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    id_libro = table.Column<int>(type: "int", nullable: false),
                    id_horario = table.Column<int>(type: "int", nullable: false),
                    curso = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    aula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    fecha_ini = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    fecha_fin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    capacidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CURSO", x => x.id_aula);
                    table.ForeignKey(
                        name: "FK_CURSO_DOCENTE_id_docente",
                        column: x => x.id_docente,
                        principalTable: "DOCENTE",
                        principalColumn: "id_docente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CURSO_HORARIO_id_horario",
                        column: x => x.id_horario,
                        principalTable: "HORARIO",
                        principalColumn: "id_horario",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CURSO_LIBRO_id_libro",
                        column: x => x.id_libro,
                        principalTable: "LIBRO",
                        principalColumn: "id_libro",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CURSO_MODULO_id_modulo",
                        column: x => x.id_modulo,
                        principalTable: "MODULO",
                        principalColumn: "id_modulo",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "EXAMEN",
                columns: table => new
                {
                    id_examen = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_docente = table.Column<int>(type: "int", nullable: false),
                    fecha = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    aula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    id_alumno = table.Column<int>(type: "int", nullable: false),
                    notalibro = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ponderado = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    promedio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    observacion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EXAMEN", x => x.id_examen);
                    table.ForeignKey(
                        name: "FK_EXAMEN_ALUMNO_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "ALUMNO",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EXAMEN_DOCENTE_id_docente",
                        column: x => x.id_docente,
                        principalTable: "DOCENTE",
                        principalColumn: "id_docente",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "CURALUM",
                columns: table => new
                {
                    id_curalum = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_alumno = table.Column<int>(type: "int", nullable: false),
                    id_aula = table.Column<int>(type: "int", nullable: false),
                    contador = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CURALUM", x => x.id_curalum);
                    table.ForeignKey(
                        name: "FK_CURALUM_ALUMNO_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "ALUMNO",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CURALUM_CURSO_id_aula",
                        column: x => x.id_aula,
                        principalTable: "CURSO",
                        principalColumn: "id_aula",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PROM_GENERAL",
                columns: table => new
                {
                    id_promgeneral = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_alumno = table.Column<int>(type: "int", nullable: false),
                    id_examen = table.Column<int>(type: "int", nullable: false),
                    id_practica = table.Column<int>(type: "int", nullable: false),
                    prom_exa = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    prom_prac = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    prom_general = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    observacion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROM_GENERAL", x => x.id_promgeneral);
                    table.ForeignKey(
                        name: "FK_PROM_GENERAL_ALUMNO_id_alumno",
                        column: x => x.id_alumno,
                        principalTable: "ALUMNO",
                        principalColumn: "id_alumno",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PROM_GENERAL_EXAMEN_id_examen",
                        column: x => x.id_examen,
                        principalTable: "EXAMEN",
                        principalColumn: "id_examen",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_PROM_GENERAL_PRACTICA_id_practica",
                        column: x => x.id_practica,
                        principalTable: "PRACTICA",
                        principalColumn: "id_practica",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ALUMNO_id_beca",
                table: "ALUMNO",
                column: "id_beca");

            migrationBuilder.CreateIndex(
                name: "IX_ALUMNO_id_filial",
                table: "ALUMNO",
                column: "id_filial");

            migrationBuilder.CreateIndex(
                name: "IX_ALUMNO_id_grado",
                table: "ALUMNO",
                column: "id_grado");

            migrationBuilder.CreateIndex(
                name: "IX_ALUMNO_id_idioma",
                table: "ALUMNO",
                column: "id_idioma");

            migrationBuilder.CreateIndex(
                name: "IX_ALUMNO_id_rol",
                table: "ALUMNO",
                column: "id_rol");

            migrationBuilder.CreateIndex(
                name: "IX_ASISTENCIA_id_alumno",
                table: "ASISTENCIA",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "IX_ASISTENCIA_id_docente",
                table: "ASISTENCIA",
                column: "id_docente");

            migrationBuilder.CreateIndex(
                name: "IX_CURALUM_id_alumno",
                table: "CURALUM",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "IX_CURALUM_id_aula",
                table: "CURALUM",
                column: "id_aula");

            migrationBuilder.CreateIndex(
                name: "IX_CURSO_id_docente",
                table: "CURSO",
                column: "id_docente");

            migrationBuilder.CreateIndex(
                name: "IX_CURSO_id_horario",
                table: "CURSO",
                column: "id_horario");

            migrationBuilder.CreateIndex(
                name: "IX_CURSO_id_libro",
                table: "CURSO",
                column: "id_libro");

            migrationBuilder.CreateIndex(
                name: "IX_CURSO_id_modulo",
                table: "CURSO",
                column: "id_modulo");

            migrationBuilder.CreateIndex(
                name: "IX_DOCENTE_id_filial",
                table: "DOCENTE",
                column: "id_filial");

            migrationBuilder.CreateIndex(
                name: "IX_DOCENTE_id_grado",
                table: "DOCENTE",
                column: "id_grado");

            migrationBuilder.CreateIndex(
                name: "IX_DOCENTE_id_rol",
                table: "DOCENTE",
                column: "id_rol");

            migrationBuilder.CreateIndex(
                name: "IX_EXAMEN_id_alumno",
                table: "EXAMEN",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "IX_EXAMEN_id_docente",
                table: "EXAMEN",
                column: "id_docente");

            migrationBuilder.CreateIndex(
                name: "IX_LIBRO_id_modulo",
                table: "LIBRO",
                column: "id_modulo");

            migrationBuilder.CreateIndex(
                name: "IX_PENSION_id_alumno",
                table: "PENSION",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "IX_PRACTICA_id_alumno",
                table: "PRACTICA",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "IX_PROM_GENERAL_id_alumno",
                table: "PROM_GENERAL",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "IX_PROM_GENERAL_id_examen",
                table: "PROM_GENERAL",
                column: "id_examen",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PROM_GENERAL_id_practica",
                table: "PROM_GENERAL",
                column: "id_practica");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIO_id_filial",
                table: "USUARIO",
                column: "id_filial");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIO_id_grado",
                table: "USUARIO",
                column: "id_grado");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIO_id_rol",
                table: "USUARIO",
                column: "id_rol");

            migrationBuilder.CreateIndex(
                name: "IX_VENTA_id_alumno",
                table: "VENTA",
                column: "id_alumno");

            migrationBuilder.CreateIndex(
                name: "IX_VENTA_id_libro",
                table: "VENTA",
                column: "id_libro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ASISTENCIA");

            migrationBuilder.DropTable(
                name: "CURALUM");

            migrationBuilder.DropTable(
                name: "PENSION");

            migrationBuilder.DropTable(
                name: "PROM_GENERAL");

            migrationBuilder.DropTable(
                name: "USUARIO");

            migrationBuilder.DropTable(
                name: "VENTA");

            migrationBuilder.DropTable(
                name: "CURSO");

            migrationBuilder.DropTable(
                name: "EXAMEN");

            migrationBuilder.DropTable(
                name: "PRACTICA");

            migrationBuilder.DropTable(
                name: "HORARIO");

            migrationBuilder.DropTable(
                name: "LIBRO");

            migrationBuilder.DropTable(
                name: "DOCENTE");

            migrationBuilder.DropTable(
                name: "ALUMNO");

            migrationBuilder.DropTable(
                name: "MODULO");

            migrationBuilder.DropTable(
                name: "BECA");

            migrationBuilder.DropTable(
                name: "FILIAL");

            migrationBuilder.DropTable(
                name: "GRADO");

            migrationBuilder.DropTable(
                name: "IDIOMA");

            migrationBuilder.DropTable(
                name: "ROL");
        }
    }
}
