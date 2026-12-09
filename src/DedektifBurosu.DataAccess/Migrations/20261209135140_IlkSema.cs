using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkSema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dedektifler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Rutbe = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    KapattigiVakaSayisi = table.Column<int>(type: "INTEGER", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Yas = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dedektifler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Deliller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VakaId = table.Column<int>(type: "INTEGER", nullable: false),
                    SupheliId = table.Column<int>(type: "INTEGER", nullable: true),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    BulunmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SahteMi = table.Column<bool>(type: "INTEGER", nullable: false),
                    DelilTuru = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    OrijinalMi = table.Column<bool>(type: "INTEGER", nullable: true),
                    ImzaliMi = table.Column<bool>(type: "INTEGER", nullable: true),
                    Kalite = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    KameraKonumu = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    NetlikYuzdesi = table.Column<double>(type: "REAL", nullable: true),
                    TanikAdi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Ifade = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Iliski = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    GorusMesafesiMetre = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deliller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Supheliler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VakaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Motivasyon = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    AlibiVarMi = table.Column<bool>(type: "INTEGER", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Yas = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supheliler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vakalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Baslik = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Tur = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    AcilisTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    DedektifId = table.Column<int>(type: "INTEGER", nullable: true),
                    SucluSupheliId = table.Column<int>(type: "INTEGER", nullable: true),
                    KapanisTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    KapanisNotu = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vakalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vakalar_Dedektifler_DedektifId",
                        column: x => x.DedektifId,
                        principalTable: "Dedektifler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vakalar_Supheliler_SucluSupheliId",
                        column: x => x.SucluSupheliId,
                        principalTable: "Supheliler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Deliller_SupheliId",
                table: "Deliller",
                column: "SupheliId");

            migrationBuilder.CreateIndex(
                name: "IX_Deliller_VakaId",
                table: "Deliller",
                column: "VakaId");

            migrationBuilder.CreateIndex(
                name: "IX_Supheliler_VakaId",
                table: "Supheliler",
                column: "VakaId");

            migrationBuilder.CreateIndex(
                name: "IX_Vakalar_DedektifId",
                table: "Vakalar",
                column: "DedektifId");

            migrationBuilder.CreateIndex(
                name: "IX_Vakalar_SucluSupheliId",
                table: "Vakalar",
                column: "SucluSupheliId");

            migrationBuilder.AddForeignKey(
                name: "FK_Deliller_Supheliler_SupheliId",
                table: "Deliller",
                column: "SupheliId",
                principalTable: "Supheliler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Deliller_Vakalar_VakaId",
                table: "Deliller",
                column: "VakaId",
                principalTable: "Vakalar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Supheliler_Vakalar_VakaId",
                table: "Supheliler",
                column: "VakaId",
                principalTable: "Vakalar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vakalar_Supheliler_SucluSupheliId",
                table: "Vakalar");

            migrationBuilder.DropTable(
                name: "Deliller");

            migrationBuilder.DropTable(
                name: "Supheliler");

            migrationBuilder.DropTable(
                name: "Vakalar");

            migrationBuilder.DropTable(
                name: "Dedektifler");
        }
    }
}
