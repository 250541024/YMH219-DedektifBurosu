using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Bulmaca : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BulmacaCozumAciklamasi",
                table: "Vakalar",
                type: "TEXT",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BulmacaCozumYolu",
                table: "Vakalar",
                type: "TEXT",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BulmacaGercekSucluId",
                table: "Vakalar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BulmacaOlayAnlatimi",
                table: "Vakalar",
                type: "TEXT",
                maxLength: 5000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BulmacaCozumAciklamasi",
                table: "Vakalar");

            migrationBuilder.DropColumn(
                name: "BulmacaCozumYolu",
                table: "Vakalar");

            migrationBuilder.DropColumn(
                name: "BulmacaGercekSucluId",
                table: "Vakalar");

            migrationBuilder.DropColumn(
                name: "BulmacaOlayAnlatimi",
                table: "Vakalar");
        }
    }
}
