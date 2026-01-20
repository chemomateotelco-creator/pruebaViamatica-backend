using Microsoft.EntityFrameworkCore.Migrations;

namespace PruebaViamatica.Migrations
{
    public partial class cambioenRolOpcion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolesOpciones_Opciones_OpcionId",
                table: "RolesOpciones");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesOpciones_Roles_RolId",
                table: "RolesOpciones");

            migrationBuilder.DropIndex(
                name: "IX_RolesOpciones_OpcionId",
                table: "RolesOpciones");

            migrationBuilder.DropIndex(
                name: "IX_RolesOpciones_RolId",
                table: "RolesOpciones");

            migrationBuilder.DropColumn(
                name: "OpcionId",
                table: "RolesOpciones");

            migrationBuilder.DropColumn(
                name: "RolId",
                table: "RolesOpciones");

            migrationBuilder.CreateIndex(
                name: "IX_RolesOpciones_IdOpcion",
                table: "RolesOpciones",
                column: "IdOpcion");

            migrationBuilder.AddForeignKey(
                name: "FK_RolesOpciones_Opciones_IdOpcion",
                table: "RolesOpciones",
                column: "IdOpcion",
                principalTable: "Opciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesOpciones_Roles_IdRol",
                table: "RolesOpciones",
                column: "IdRol",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolesOpciones_Opciones_IdOpcion",
                table: "RolesOpciones");

            migrationBuilder.DropForeignKey(
                name: "FK_RolesOpciones_Roles_IdRol",
                table: "RolesOpciones");

            migrationBuilder.DropIndex(
                name: "IX_RolesOpciones_IdOpcion",
                table: "RolesOpciones");

            migrationBuilder.AddColumn<int>(
                name: "OpcionId",
                table: "RolesOpciones",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RolId",
                table: "RolesOpciones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolesOpciones_OpcionId",
                table: "RolesOpciones",
                column: "OpcionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolesOpciones_RolId",
                table: "RolesOpciones",
                column: "RolId");

            migrationBuilder.AddForeignKey(
                name: "FK_RolesOpciones_Opciones_OpcionId",
                table: "RolesOpciones",
                column: "OpcionId",
                principalTable: "Opciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RolesOpciones_Roles_RolId",
                table: "RolesOpciones",
                column: "RolId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
