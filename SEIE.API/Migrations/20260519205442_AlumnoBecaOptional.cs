using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEIE.API.Migrations
{
    /// <inheritdoc />
    public partial class AlumnoBecaOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ALUMNO_BECA_id_beca",
                table: "ALUMNO");

            migrationBuilder.AlterColumn<int>(
                name: "id_beca",
                table: "ALUMNO",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ALUMNO_BECA_id_beca",
                table: "ALUMNO",
                column: "id_beca",
                principalTable: "BECA",
                principalColumn: "id_beca");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ALUMNO_BECA_id_beca",
                table: "ALUMNO");

            migrationBuilder.AlterColumn<int>(
                name: "id_beca",
                table: "ALUMNO",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ALUMNO_BECA_id_beca",
                table: "ALUMNO",
                column: "id_beca",
                principalTable: "BECA",
                principalColumn: "id_beca",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
