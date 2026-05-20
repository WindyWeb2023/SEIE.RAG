using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEIE.API.Migrations
{
    /// <inheritdoc />
    public partial class FixedAsistenciaCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ASISTENCIA_ALUMNO_id_alumno",
                table: "ASISTENCIA");

            migrationBuilder.DropForeignKey(
                name: "FK_ASISTENCIA_DOCENTE_id_docente",
                table: "ASISTENCIA");

            migrationBuilder.AddForeignKey(
                name: "FK_ASISTENCIA_ALUMNO_id_alumno",
                table: "ASISTENCIA",
                column: "id_alumno",
                principalTable: "ALUMNO",
                principalColumn: "id_alumno",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ASISTENCIA_DOCENTE_id_docente",
                table: "ASISTENCIA",
                column: "id_docente",
                principalTable: "DOCENTE",
                principalColumn: "id_docente",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ASISTENCIA_ALUMNO_id_alumno",
                table: "ASISTENCIA");

            migrationBuilder.DropForeignKey(
                name: "FK_ASISTENCIA_DOCENTE_id_docente",
                table: "ASISTENCIA");

            migrationBuilder.AddForeignKey(
                name: "FK_ASISTENCIA_ALUMNO_id_alumno",
                table: "ASISTENCIA",
                column: "id_alumno",
                principalTable: "ALUMNO",
                principalColumn: "id_alumno",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ASISTENCIA_DOCENTE_id_docente",
                table: "ASISTENCIA",
                column: "id_docente",
                principalTable: "DOCENTE",
                principalColumn: "id_docente",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
