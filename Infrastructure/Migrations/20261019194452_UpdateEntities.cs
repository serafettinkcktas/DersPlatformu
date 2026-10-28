using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bolum_kullanici");

            migrationBuilder.DropTable(
                name: "kullanici_rol");

            migrationBuilder.DropTable(
                name: "rol");

            migrationBuilder.DropIndex(
                name: "IX_ders_ogretmen_ders_acilisi_id",
                table: "ders_ogretmen");

            migrationBuilder.DropIndex(
                name: "IX_bildirim_kullanici_id_okundu_mu_olusturulma_zamani",
                table: "bildirim");

            migrationBuilder.DropColumn(
                name: "baslatan_taraf",
                table: "ders_katilim_talebi");

            migrationBuilder.DropColumn(
                name: "okundu_mu",
                table: "bildirim");

            migrationBuilder.RenameColumn(
                name: "asil_ogretmen_mi",
                table: "ders_ogretmen",
                newName: "basvuru_acik_mi");

            migrationBuilder.AddColumn<Guid>(
                name: "bolum_id",
                table: "kullanici",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "rol",
                table: "kullanici",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_kullanici_bolum_id",
                table: "kullanici",
                column: "bolum_id");

            migrationBuilder.CreateIndex(
                name: "IX_bildirim_kullanici_id_okunma_zamani_olusturulma_zamani",
                table: "bildirim",
                columns: new[] { "kullanici_id", "okunma_zamani", "olusturulma_zamani" });

            migrationBuilder.AddForeignKey(
                name: "FK_kullanici_bolum_bolum_id",
                table: "kullanici",
                column: "bolum_id",
                principalTable: "bolum",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_kullanici_bolum_bolum_id",
                table: "kullanici");

            migrationBuilder.DropIndex(
                name: "IX_kullanici_bolum_id",
                table: "kullanici");

            migrationBuilder.DropIndex(
                name: "IX_bildirim_kullanici_id_okunma_zamani_olusturulma_zamani",
                table: "bildirim");

            migrationBuilder.DropColumn(
                name: "bolum_id",
                table: "kullanici");

            migrationBuilder.DropColumn(
                name: "rol",
                table: "kullanici");

            migrationBuilder.RenameColumn(
                name: "basvuru_acik_mi",
                table: "ders_ogretmen",
                newName: "asil_ogretmen_mi");

            migrationBuilder.AddColumn<string>(
                name: "baslatan_taraf",
                table: "ders_katilim_talebi",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "okundu_mu",
                table: "bildirim",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "bolum_kullanici",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    bolum_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kullanici_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ayrilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    katilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bolum_kullanici", x => x.id);
                    table.ForeignKey(
                        name: "FK_bolum_kullanici_bolum_bolum_id",
                        column: x => x.bolum_id,
                        principalTable: "bolum",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_bolum_kullanici_kullanici_kullanici_id",
                        column: x => x.kullanici_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "rol",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rol", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "kullanici_rol",
                columns: table => new
                {
                    kullanici_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    rol_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kullanici_rol", x => new { x.kullanici_id, x.rol_id });
                    table.ForeignKey(
                        name: "FK_kullanici_rol_kullanici_kullanici_id",
                        column: x => x.kullanici_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_kullanici_rol_rol_rol_id",
                        column: x => x.rol_id,
                        principalTable: "rol",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogretmen_ders_acilisi_id",
                table: "ders_ogretmen",
                column: "ders_acilisi_id",
                unique: true,
                filter: "[asil_ogretmen_mi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_bildirim_kullanici_id_okundu_mu_olusturulma_zamani",
                table: "bildirim",
                columns: new[] { "kullanici_id", "okundu_mu", "olusturulma_zamani" });

            migrationBuilder.CreateIndex(
                name: "IX_bolum_kullanici_bolum_id_kullanici_id",
                table: "bolum_kullanici",
                columns: new[] { "bolum_id", "kullanici_id" },
                unique: true,
                filter: "[ayrilma_zamani] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_bolum_kullanici_kullanici_id",
                table: "bolum_kullanici",
                column: "kullanici_id");

            migrationBuilder.CreateIndex(
                name: "IX_kullanici_rol_rol_id",
                table: "kullanici_rol",
                column: "rol_id");

            migrationBuilder.CreateIndex(
                name: "IX_rol_ad",
                table: "rol",
                column: "ad",
                unique: true);
        }
    }
}
