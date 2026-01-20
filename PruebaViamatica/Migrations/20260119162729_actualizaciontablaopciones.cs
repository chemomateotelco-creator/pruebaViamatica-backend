using Microsoft.EntityFrameworkCore.Migrations;

namespace PruebaViamatica.Migrations
{
    public partial class actualizaciontablaopciones : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Estado",
                table: "Opciones",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Opciones");
        }
    }
}
