using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diamond.API.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAuditoriaEmpleados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioVenta",
                table: "Ventas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioPreparacion",
                table: "Pedidos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioRegistro",
                table: "Pedidos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdUsuarioVenta",
                table: "Ventas",
                column: "IdUsuarioVenta");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_IdUsuarioPreparacion",
                table: "Pedidos",
                column: "IdUsuarioPreparacion");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_IdUsuarioRegistro",
                table: "Pedidos",
                column: "IdUsuarioRegistro");

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Usuarios_IdUsuarioPreparacion",
                table: "Pedidos",
                column: "IdUsuarioPreparacion",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Usuarios_IdUsuarioRegistro",
                table: "Pedidos",
                column: "IdUsuarioRegistro",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Usuarios_IdUsuarioVenta",
                table: "Ventas",
                column: "IdUsuarioVenta",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Usuarios_IdUsuarioPreparacion",
                table: "Pedidos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Usuarios_IdUsuarioRegistro",
                table: "Pedidos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Usuarios_IdUsuarioVenta",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_IdUsuarioVenta",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_IdUsuarioPreparacion",
                table: "Pedidos");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_IdUsuarioRegistro",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "IdUsuarioVenta",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "IdUsuarioPreparacion",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "IdUsuarioRegistro",
                table: "Pedidos");
        }
    }
}
