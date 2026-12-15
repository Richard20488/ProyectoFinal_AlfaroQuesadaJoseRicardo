using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Migrations
{
    /// <inheritdoc />
    public partial class VincularEstudiantesIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Estudiantes",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_IdentityUserId",
                table: "Estudiantes",
                column: "IdentityUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiantes_AspNetUsers_IdentityUserId",
                table: "Estudiantes",
                column: "IdentityUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estudiantes_AspNetUsers_IdentityUserId",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_IdentityUserId",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Estudiantes");
        }
    }
}
