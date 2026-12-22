using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class TanikTutumu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LehineMi",
                table: "Deliller",
                type: "INTEGER",
                nullable: true);

            // Eski tanık kayıtlarının tutumu bilinmiyor; önceki davranış gibi aleyhte sayılırlar.
            migrationBuilder.Sql("UPDATE Deliller SET LehineMi = 0 WHERE DelilTuru = 'TanikIfadesi'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LehineMi",
                table: "Deliller");
        }
    }
}
