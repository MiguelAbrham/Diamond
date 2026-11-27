using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diamond.API.Migrations
{
    /// <inheritdoc />
    public partial class AgregarModoPreparacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ModoPreparacion",
                table: "Productos",
                type: "varchar(3000)",
                maxLength: 3000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModoPreparacion",
                table: "Productos");
        }
    }
}
