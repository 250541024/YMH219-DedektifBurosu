using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SorguTutanagi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SorguTutanagi",
                table: "Supheliler",
                type: "TEXT",
                maxLength: 4000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SorguTutanagi",
                table: "Supheliler");
        }
    }
}
