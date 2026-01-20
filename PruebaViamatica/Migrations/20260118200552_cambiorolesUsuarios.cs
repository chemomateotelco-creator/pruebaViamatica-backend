using Microsoft.EntityFrameworkCore.Migrations;

namespace PruebaViamatica.Migrations
{
    public partial class cambiorolesUsuarios : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolesUsuarios_Roles_RolId",
                table: "RolesUsuarios");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesUsuarios_Usuarios_Usuarioid",
                table: "RolesUsuarios");

            migrationBuilder.DropIndex(
                name: "IX_RolesUsuarios_RolId",
                table: "RolesUsuarios");

            migrationBuilder.DropIndex(
                name: "IX_RolesUsuarios_Usuarioid",
                table: "RolesUsuarios");

            migrationBuilder.DropColumn(
                name: "RolId",
                table: "RolesUsuarios");

            migrationBuilder.DropColumn(
                name: "Usuarioid",
                table: "RolesUsuarios");

            migrationBuilder.CreateIndex(
                name: "IX_RolesUsuarios_IdUsuario",
                table: "RolesUsuarios",
                column: "IdUsuario");

            migrationBuilder.AddForeignKey(
                name: "FK_RolesUsuarios_Roles_IdRol",
                table: "RolesUsuarios",
                column: "IdRol",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesUsuarios_Usuarios_IdUsuario",
                table: "RolesUsuarios",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolesUsuarios_Roles_IdRol",
                table: "RolesUsuarios");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesUsuarios_Usuarios_IdUsuario",
                table: "RolesUsuarios");

            migrationBuilder.DropIndex(
                name: "IX_RolesUsuarios_IdUsuario",
                table: "RolesUsuarios");

            migrationBuilder.AddColumn<int>(
                name: "RolId",
                table: "RolesUsuarios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Usuarioid",
                table: "RolesUsuarios",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolesUsuarios_RolId",
                table: "RolesUsuarios",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_RolesUsuarios_Usuarioid",
                table: "RolesUsuarios",
                column: "Usuarioid");

            migrationBuilder.AddForeignKey(
                name: "FK_RolesUsuarios_Roles_RolId",
                table: "RolesUsuarios",
                column: "RolId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesUsuarios_Usuarios_Usuarioid",
                table: "RolesUsuarios",
                column: "Usuarioid",
                principalTable: "Usuarios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
