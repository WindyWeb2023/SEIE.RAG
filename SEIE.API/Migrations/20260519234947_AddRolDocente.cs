using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEIE.API.Migrations
{
    /// <inheritdoc />
    public partial class AddRolDocente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Insertar rol Docente si no existe (IdRol = 6)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.ROL WHERE nombre_rol = 'Docente')
                BEGIN
                    SET IDENTITY_INSERT dbo.ROL ON;
                    INSERT INTO dbo.ROL (id_rol, nombre_rol) VALUES (6, 'Docente');
                    SET IDENTITY_INSERT dbo.ROL OFF;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM dbo.ROL WHERE id_rol = 6 AND nombre_rol = 'Docente'");
        }
    }
}
