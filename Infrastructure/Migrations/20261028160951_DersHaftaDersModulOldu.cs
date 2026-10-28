using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DersHaftaDersModulOldu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_egitim_kaynagi_ders_hafta_ders_hafta_id",
                table: "egitim_kaynagi");

            migrationBuilder.DropForeignKey(
                name: "FK_odev_ders_hafta_ders_hafta_id",
                table: "odev");

            migrationBuilder.DropForeignKey(
                name: "FK_sohbet_odasi_ders_hafta_ders_hafta_id",
                table: "sohbet_odasi");

            migrationBuilder.DropTable(
                name: "ders_hafta");

            migrationBuilder.RenameColumn(
                name: "ders_hafta_id",
                table: "sohbet_odasi",
                newName: "ders_modul_id");

            migrationBuilder.RenameIndex(
                name: "IX_sohbet_odasi_ders_hafta_id",
                table: "sohbet_odasi",
                newName: "IX_sohbet_odasi_ders_modul_id");

            migrationBuilder.RenameColumn(
                name: "ders_hafta_id",
                table: "odev",
                newName: "ders_modul_id");

            migrationBuilder.RenameIndex(
                name: "IX_odev_ders_hafta_id",
                table: "odev",
                newName: "IX_odev_ders_modul_id");

            migrationBuilder.RenameColumn(
                name: "ders_hafta_id",
                table: "egitim_kaynagi",
                newName: "ders_modul_id");

            migrationBuilder.RenameIndex(
                name: "IX_egitim_kaynagi_ders_hafta_id",
                table: "egitim_kaynagi",
                newName: "IX_egitim_kaynagi_ders_modul_id");

            migrationBuilder.CreateTable(
                name: "ders_modul",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sira = table.Column<int>(type: "int", nullable: false),
                    baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    yayinda_mi = table.Column<bool>(type: "bit", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders_modul", x => x.id);
                    table.ForeignKey(
                        name: "FK_ders_modul_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ders_modul_ders_acilisi_id_sira",
                table: "ders_modul",
                columns: new[] { "ders_acilisi_id", "sira" });

            migrationBuilder.AddForeignKey(
                name: "FK_egitim_kaynagi_ders_modul_ders_modul_id",
                table: "egitim_kaynagi",
                column: "ders_modul_id",
                principalTable: "ders_modul",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_odev_ders_modul_ders_modul_id",
                table: "odev",
                column: "ders_modul_id",
                principalTable: "ders_modul",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_sohbet_odasi_ders_modul_ders_modul_id",
                table: "sohbet_odasi",
                column: "ders_modul_id",
                principalTable: "ders_modul",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_egitim_kaynagi_ders_modul_ders_modul_id",
                table: "egitim_kaynagi");

            migrationBuilder.DropForeignKey(
                name: "FK_odev_ders_modul_ders_modul_id",
                table: "odev");

            migrationBuilder.DropForeignKey(
                name: "FK_sohbet_odasi_ders_modul_ders_modul_id",
                table: "sohbet_odasi");

            migrationBuilder.DropTable(
                name: "ders_modul");

            migrationBuilder.RenameColumn(
                name: "ders_modul_id",
                table: "sohbet_odasi",
                newName: "ders_hafta_id");

            migrationBuilder.RenameIndex(
                name: "IX_sohbet_odasi_ders_modul_id",
                table: "sohbet_odasi",
                newName: "IX_sohbet_odasi_ders_hafta_id");

            migrationBuilder.RenameColumn(
                name: "ders_modul_id",
                table: "odev",
                newName: "ders_hafta_id");

            migrationBuilder.RenameIndex(
                name: "IX_odev_ders_modul_id",
                table: "odev",
                newName: "IX_odev_ders_hafta_id");

            migrationBuilder.RenameColumn(
                name: "ders_modul_id",
                table: "egitim_kaynagi",
                newName: "ders_hafta_id");

            migrationBuilder.RenameIndex(
                name: "IX_egitim_kaynagi_ders_modul_id",
                table: "egitim_kaynagi",
                newName: "IX_egitim_kaynagi_ders_hafta_id");

            migrationBuilder.CreateTable(
                name: "ders_hafta",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    baslangic_tarihi = table.Column<DateOnly>(type: "date", nullable: true),
                    baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    bitis_tarihi = table.Column<DateOnly>(type: "date", nullable: true),
                    hafta_numarasi = table.Column<int>(type: "int", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    yayinda_mi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders_hafta", x => x.id);
                    table.ForeignKey(
                        name: "FK_ders_hafta_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ders_hafta_ders_acilisi_id_hafta_numarasi",
                table: "ders_hafta",
                columns: new[] { "ders_acilisi_id", "hafta_numarasi" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_egitim_kaynagi_ders_hafta_ders_hafta_id",
                table: "egitim_kaynagi",
                column: "ders_hafta_id",
                principalTable: "ders_hafta",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_odev_ders_hafta_ders_hafta_id",
                table: "odev",
                column: "ders_hafta_id",
                principalTable: "ders_hafta",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_sohbet_odasi_ders_hafta_ders_hafta_id",
                table: "sohbet_odasi",
                column: "ders_hafta_id",
                principalTable: "ders_hafta",
                principalColumn: "id");
        }
    }
}
