using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OlayAnlatimi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BulmacaOlayAnlatimi",
                table: "Vakalar",
                newName: "OlayAnlatimi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OlayAnlatimi",
                table: "Vakalar",
                newName: "BulmacaOlayAnlatimi");
        }
    }
}
