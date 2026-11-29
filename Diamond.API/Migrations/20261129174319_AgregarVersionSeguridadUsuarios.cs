using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diamond.API.Migrations
{
    /// <inheritdoc />
    public partial class AgregarVersionSeguridadUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VersionSeguridad",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VersionSeguridad",
                table: "Usuarios");
        }
    }
}
