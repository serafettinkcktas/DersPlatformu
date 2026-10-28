using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DersKatilimciBirlestirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_odev_ders_ogretmen_ders_ogretmen_id_ders_acilisi_id",
                table: "odev");

            migrationBuilder.DropForeignKey(
                name: "FK_sohbet_odasi_ders_ogretmen_ders_ogretmen_id",
                table: "sohbet_odasi");

            migrationBuilder.DropTable(
                name: "ders_katilim_talebi");

            migrationBuilder.DropTable(
                name: "ders_ogrenci");

            migrationBuilder.DropTable(
                name: "ders_ogretmen");

            migrationBuilder.DropIndex(
                name: "IX_sohbet_odasi_ders_ogretmen_id",
                table: "sohbet_odasi");

            migrationBuilder.DropIndex(
                name: "IX_odev_ders_ogretmen_id_ders_acilisi_id",
                table: "odev");

            migrationBuilder.AddColumn<Guid>(
                name: "fakulte_id",
                table: "bolum",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "ogretmen_rolu",
                table: "sohbet_odasi",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                computedColumnSql: "CASE WHEN [ders_ogretmen_id] IS NULL THEN NULL ELSE CAST(N'OGRETMEN' AS nvarchar(30)) END",
                stored: true);

            migrationBuilder.AddColumn<string>(
                name: "ogretmen_rolu",
                table: "odev",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                computedColumnSql: "CAST(N'OGRETMEN' AS nvarchar(30))",
                stored: true);

            migrationBuilder.CreateTable(
                name: "ders_katilimci",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kullanici_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    katilimci_rolu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kayit_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ogrenci_durumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    cikarilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    cikaran_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders_katilimci", x => x.id);
                    table.UniqueConstraint("AK_ders_katilimci_id_ders_acilisi_id_katilimci_rolu", x => new { x.id, x.ders_acilisi_id, x.katilimci_rolu });
                    table.CheckConstraint("CK_ders_katilimci_rol_durum", "([katilimci_rolu] = 'OGRETMEN' AND [ogrenci_durumu] IS NULL) OR ([katilimci_rolu] = 'OGRENCI' AND [ogrenci_durumu] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ders_katilimci_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ders_katilimci_kullanici_cikaran_id",
                        column: x => x.cikaran_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ders_katilimci_kullanici_kullanici_id",
                        column: x => x.kullanici_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "fakulte",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fakulte", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_odasi_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "sohbet_odasi",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id", "ogretmen_rolu" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_sohbet_odasi_ogretmen_acilis",
                table: "sohbet_odasi",
                sql: "[ders_ogretmen_id] IS NULL OR [ders_acilisi_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_odev_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "odev",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id", "ogretmen_rolu" });

            migrationBuilder.CreateIndex(
                name: "IX_bolum_fakulte_id",
                table: "bolum",
                column: "fakulte_id");

            migrationBuilder.CreateIndex(
                name: "IX_ders_katilimci_aktif_ogrenci",
                table: "ders_katilimci",
                columns: new[] { "ders_acilisi_id", "kullanici_id" },
                unique: true,
                filter: "[ogrenci_durumu] = 'AKTIF'");

            migrationBuilder.CreateIndex(
                name: "IX_ders_katilimci_cikaran_id",
                table: "ders_katilimci",
                column: "cikaran_id");

            migrationBuilder.CreateIndex(
                name: "IX_ders_katilimci_kullanici_id",
                table: "ders_katilimci",
                column: "kullanici_id");

            migrationBuilder.CreateIndex(
                name: "IX_ders_katilimci_ogretmen",
                table: "ders_katilimci",
                columns: new[] { "ders_acilisi_id", "kullanici_id" },
                unique: true,
                filter: "[ogrenci_durumu] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_fakulte_ad",
                table: "fakulte",
                column: "ad",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_bolum_fakulte_fakulte_id",
                table: "bolum",
                column: "fakulte_id",
                principalTable: "fakulte",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_odev_ders_katilimci_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "odev",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id", "ogretmen_rolu" },
                principalTable: "ders_katilimci",
                principalColumns: new[] { "id", "ders_acilisi_id", "katilimci_rolu" });

            migrationBuilder.AddForeignKey(
                name: "FK_sohbet_odasi_ders_katilimci_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "sohbet_odasi",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id", "ogretmen_rolu" },
                principalTable: "ders_katilimci",
                principalColumns: new[] { "id", "ders_acilisi_id", "katilimci_rolu" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bolum_fakulte_fakulte_id",
                table: "bolum");

            migrationBuilder.DropForeignKey(
                name: "FK_odev_ders_katilimci_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "odev");

            migrationBuilder.DropForeignKey(
                name: "FK_sohbet_odasi_ders_katilimci_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "sohbet_odasi");

            migrationBuilder.DropTable(
                name: "ders_katilimci");

            migrationBuilder.DropTable(
                name: "fakulte");

            migrationBuilder.DropIndex(
                name: "IX_sohbet_odasi_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "sohbet_odasi");

            migrationBuilder.DropCheckConstraint(
                name: "CK_sohbet_odasi_ogretmen_acilis",
                table: "sohbet_odasi");

            migrationBuilder.DropIndex(
                name: "IX_odev_ders_ogretmen_id_ders_acilisi_id_ogretmen_rolu",
                table: "odev");

            migrationBuilder.DropIndex(
                name: "IX_bolum_fakulte_id",
                table: "bolum");

            migrationBuilder.DropColumn(
                name: "ogretmen_rolu",
                table: "sohbet_odasi");

            migrationBuilder.DropColumn(
                name: "ogretmen_rolu",
                table: "odev");

            migrationBuilder.DropColumn(
                name: "fakulte_id",
                table: "bolum");

            migrationBuilder.CreateTable(
                name: "ders_ogretmen",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ogretmen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    basvuru_acik_mi = table.Column<bool>(type: "bit", nullable: false),
                    gorevlendirilme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders_ogretmen", x => x.id);
                    table.UniqueConstraint("AK_ders_ogretmen_id_ders_acilisi_id", x => new { x.id, x.ders_acilisi_id });
                    table.ForeignKey(
                        name: "FK_ders_ogretmen_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ders_ogretmen_kullanici_ogretmen_id",
                        column: x => x.ogretmen_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ders_katilim_talebi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_ogretmen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ogrenci_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    satir_surumu = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    yanitlanma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders_katilim_talebi", x => x.id);
                    table.ForeignKey(
                        name: "FK_ders_katilim_talebi_ders_ogretmen_ders_ogretmen_id",
                        column: x => x.ders_ogretmen_id,
                        principalTable: "ders_ogretmen",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ders_katilim_talebi_kullanici_ogrenci_id",
                        column: x => x.ogrenci_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ders_ogrenci",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cikaran_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_ogretmen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ogrenci_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cikarilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    kayit_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ogrenci_durumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders_ogrenci", x => x.id);
                    table.ForeignKey(
                        name: "FK_ders_ogrenci_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ders_ogrenci_ders_ogretmen_ders_ogretmen_id_ders_acilisi_id",
                        columns: x => new { x.ders_ogretmen_id, x.ders_acilisi_id },
                        principalTable: "ders_ogretmen",
                        principalColumns: new[] { "id", "ders_acilisi_id" });
                    table.ForeignKey(
                        name: "FK_ders_ogrenci_kullanici_cikaran_id",
                        column: x => x.cikaran_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ders_ogrenci_kullanici_ogrenci_id",
                        column: x => x.ogrenci_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_odasi_ders_ogretmen_id",
                table: "sohbet_odasi",
                column: "ders_ogretmen_id");

            migrationBuilder.CreateIndex(
                name: "IX_odev_ders_ogretmen_id_ders_acilisi_id",
                table: "odev",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id" });

            migrationBuilder.CreateIndex(
                name: "IX_ders_katilim_talebi_ders_ogretmen_id_ogrenci_id",
                table: "ders_katilim_talebi",
                columns: new[] { "ders_ogretmen_id", "ogrenci_id" },
                unique: true,
                filter: "[durum] = 'BEKLIYOR'");

            migrationBuilder.CreateIndex(
                name: "IX_ders_katilim_talebi_ogrenci_id",
                table: "ders_katilim_talebi",
                column: "ogrenci_id");

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogrenci_cikaran_id",
                table: "ders_ogrenci",
                column: "cikaran_id");

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogrenci_ders_acilisi_id_ogrenci_id",
                table: "ders_ogrenci",
                columns: new[] { "ders_acilisi_id", "ogrenci_id" },
                unique: true,
                filter: "[ogrenci_durumu] = 'AKTIF'");

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogrenci_ders_ogretmen_id_ders_acilisi_id",
                table: "ders_ogrenci",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id" });

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogrenci_ogrenci_id",
                table: "ders_ogrenci",
                column: "ogrenci_id");

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogretmen_ders_acilisi_id_ogretmen_id",
                table: "ders_ogretmen",
                columns: new[] { "ders_acilisi_id", "ogretmen_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogretmen_ogretmen_id",
                table: "ders_ogretmen",
                column: "ogretmen_id");

            migrationBuilder.AddForeignKey(
                name: "FK_odev_ders_ogretmen_ders_ogretmen_id_ders_acilisi_id",
                table: "odev",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id" },
                principalTable: "ders_ogretmen",
                principalColumns: new[] { "id", "ders_acilisi_id" });

            migrationBuilder.AddForeignKey(
                name: "FK_sohbet_odasi_ders_ogretmen_ders_ogretmen_id",
                table: "sohbet_odasi",
                column: "ders_ogretmen_id",
                principalTable: "ders_ogretmen",
                principalColumn: "id");
        }
    }
}
