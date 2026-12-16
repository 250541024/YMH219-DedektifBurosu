using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Ekipler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EkipId",
                table: "Vakalar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EkipId",
                table: "Dedektifler",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Ekipler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ekipler", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vakalar_EkipId",
                table: "Vakalar",
                column: "EkipId");

            migrationBuilder.CreateIndex(
                name: "IX_Dedektifler_EkipId",
                table: "Dedektifler",
                column: "EkipId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dedektifler_Ekipler_EkipId",
                table: "Dedektifler",
                column: "EkipId",
                principalTable: "Ekipler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Vakalar_Ekipler_EkipId",
                table: "Vakalar",
                column: "EkipId",
                principalTable: "Ekipler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dedektifler_Ekipler_EkipId",
                table: "Dedektifler");

            migrationBuilder.DropForeignKey(
                name: "FK_Vakalar_Ekipler_EkipId",
                table: "Vakalar");

            migrationBuilder.DropTable(
                name: "Ekipler");

            migrationBuilder.DropIndex(
                name: "IX_Vakalar_EkipId",
                table: "Vakalar");

            migrationBuilder.DropIndex(
                name: "IX_Dedektifler_EkipId",
                table: "Dedektifler");

            migrationBuilder.DropColumn(
                name: "EkipId",
                table: "Vakalar");

            migrationBuilder.DropColumn(
                name: "EkipId",
                table: "Dedektifler");
        }
    }
}
