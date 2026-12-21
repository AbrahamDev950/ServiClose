using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiClose.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueEmailAndTelefonoToNegocio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Negocios_Email",
                table: "Negocios",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_Telefono",
                table: "Negocios",
                column: "Telefono",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Negocios_Email",
                table: "Negocios");

            migrationBuilder.DropIndex(
                name: "IX_Negocios_Telefono",
                table: "Negocios");
        }
    }
}
