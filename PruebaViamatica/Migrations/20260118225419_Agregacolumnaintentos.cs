using Microsoft.EntityFrameworkCore.Migrations;

namespace PruebaViamatica.Migrations
{
    public partial class Agregacolumnaintentos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "intentosFallidos",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "intentosFallidos",
                table: "Usuarios");
        }
    }
}
