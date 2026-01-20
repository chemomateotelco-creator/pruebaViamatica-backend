using Microsoft.EntityFrameworkCore.Migrations;

namespace PruebaViamatica.Migrations
{
    public partial class migracioncorregida : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sesiones_Usuarios_Usuarioid",
                table: "Sesiones");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Sesiones");

            migrationBuilder.RenameColumn(
                name: "Usuarioid",
                table: "Sesiones",
                newName: "UsuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_Sesiones_Usuarioid",
                table: "Sesiones",
                newName: "IX_Sesiones_UsuarioId");

            migrationBuilder.AlterColumn<int>(
                name: "UsuarioId",
                table: "Sesiones",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Sesiones_Usuarios_UsuarioId",
                table: "Sesiones",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sesiones_Usuarios_UsuarioId",
                table: "Sesiones");

            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Sesiones",
                newName: "Usuarioid");

            migrationBuilder.RenameIndex(
                name: "IX_Sesiones_UsuarioId",
                table: "Sesiones",
                newName: "IX_Sesiones_Usuarioid");

            migrationBuilder.AlterColumn<int>(
                name: "Usuarioid",
                table: "Sesiones",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "IdUsuario",
                table: "Sesiones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Sesiones_Usuarios_Usuarioid",
                table: "Sesiones",
                column: "Usuarioid",
                principalTable: "Usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
