using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "akademik_donem",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    baslangic_tarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    bitis_tarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    aktif_mi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_akademik_donem", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bolum",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    kod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bolum", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "kullanici",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    eposta = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    sifre_ozeti = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ogrenci_numarasi = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    aktif_mi = table.Column<bool>(type: "bit", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    guncellenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kullanici", x => x.id);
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
                name: "ders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    bolum_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_kodu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    kredi = table.Column<int>(type: "int", nullable: true),
                    aktif_mi = table.Column<bool>(type: "bit", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders", x => x.id);
                    table.ForeignKey(
                        name: "FK_ders_bolum_bolum_id",
                        column: x => x.bolum_id,
                        principalTable: "bolum",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "bildirim",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kullanici_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    icerik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    bildirim_turu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ilgili_kayit_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    okundu_mu = table.Column<bool>(type: "bit", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    okunma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bildirim", x => x.id);
                    table.ForeignKey(
                        name: "FK_bildirim_kullanici_kullanici_id",
                        column: x => x.kullanici_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "bolum_kullanici",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    bolum_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kullanici_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    katilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ayrilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "ders_acilisi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    akademik_donem_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sube_kodu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    kontenjan = table.Column<int>(type: "int", nullable: true),
                    durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ders_acilisi", x => x.id);
                    table.ForeignKey(
                        name: "FK_ders_acilisi_akademik_donem_akademik_donem_id",
                        column: x => x.akademik_donem_id,
                        principalTable: "akademik_donem",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ders_acilisi_ders_ders_id",
                        column: x => x.ders_id,
                        principalTable: "ders",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ders_hafta",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    hafta_numarasi = table.Column<int>(type: "int", nullable: false),
                    baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    baslangic_tarihi = table.Column<DateOnly>(type: "date", nullable: true),
                    bitis_tarihi = table.Column<DateOnly>(type: "date", nullable: true),
                    yayinda_mi = table.Column<bool>(type: "bit", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "ders_ogretmen",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ogretmen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    asil_ogretmen_mi = table.Column<bool>(type: "bit", nullable: false),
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
                name: "egitim_kaynagi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_hafta_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    yukleyen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    kaynak_turu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    dosya_adresi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    harici_adres = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dosya_adi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    dosya_boyutu = table.Column<long>(type: "bigint", nullable: true),
                    mime_turu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    yayinda_mi = table.Column<bool>(type: "bit", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    guncellenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_egitim_kaynagi", x => x.id);
                    table.ForeignKey(
                        name: "FK_egitim_kaynagi_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_egitim_kaynagi_ders_hafta_ders_hafta_id",
                        column: x => x.ders_hafta_id,
                        principalTable: "ders_hafta",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_egitim_kaynagi_kullanici_yukleyen_id",
                        column: x => x.yukleyen_id,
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
                    baslatan_taraf = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    yanitlanma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    satir_surumu = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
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
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_ogretmen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ogrenci_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kayit_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ogrenci_durumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    cikarilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    cikaran_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "odev",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_ogretmen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_hafta_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    olusturan_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    odev_turu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    teslim_turu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    calisma_turu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    baslangic_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    son_teslim_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    gec_teslime_izin_ver = table.Column<bool>(type: "bit", nullable: false),
                    notlandirma_aktif_mi = table.Column<bool>(type: "bit", nullable: false),
                    en_yuksek_puan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    guncellenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_odev", x => x.id);
                    table.ForeignKey(
                        name: "FK_odev_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_odev_ders_hafta_ders_hafta_id",
                        column: x => x.ders_hafta_id,
                        principalTable: "ders_hafta",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_odev_ders_ogretmen_ders_ogretmen_id_ders_acilisi_id",
                        columns: x => new { x.ders_ogretmen_id, x.ders_acilisi_id },
                        principalTable: "ders_ogretmen",
                        principalColumns: new[] { "id", "ders_acilisi_id" });
                    table.ForeignKey(
                        name: "FK_odev_kullanici_olusturan_id",
                        column: x => x.olusturan_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "odev_grubu",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    odev_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_odev_grubu", x => x.id);
                    table.UniqueConstraint("AK_odev_grubu_id_odev_id", x => new { x.id, x.odev_id });
                    table.ForeignKey(
                        name: "FK_odev_grubu_odev_odev_id",
                        column: x => x.odev_id,
                        principalTable: "odev",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "odev_calismasi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    odev_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ogrenci_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    grup_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    gorevlendirilme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    guncellenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    tamamlanma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    satir_surumu = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_odev_calismasi", x => x.id);
                    table.CheckConstraint("CK_odev_calismasi_tek_sahip", "([ogrenci_id] IS NOT NULL AND [grup_id] IS NULL) OR ([ogrenci_id] IS NULL AND [grup_id] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_odev_calismasi_kullanici_ogrenci_id",
                        column: x => x.ogrenci_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_odev_calismasi_odev_grubu_grup_id_odev_id",
                        columns: x => new { x.grup_id, x.odev_id },
                        principalTable: "odev_grubu",
                        principalColumns: new[] { "id", "odev_id" });
                    table.ForeignKey(
                        name: "FK_odev_calismasi_odev_odev_id",
                        column: x => x.odev_id,
                        principalTable: "odev",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "odev_grup_uyesi",
                columns: table => new
                {
                    grup_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ogrenci_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    katilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_odev_grup_uyesi", x => new { x.grup_id, x.ogrenci_id });
                    table.ForeignKey(
                        name: "FK_odev_grup_uyesi_kullanici_ogrenci_id",
                        column: x => x.ogrenci_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_odev_grup_uyesi_odev_grubu_grup_id",
                        column: x => x.grup_id,
                        principalTable: "odev_grubu",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "sohbet_odasi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ders_acilisi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ders_hafta_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    odev_calismasi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ders_ogretmen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    sohbet_turu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    olusturan_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    aktif_mi = table.Column<bool>(type: "bit", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sohbet_odasi", x => x.id);
                    table.ForeignKey(
                        name: "FK_sohbet_odasi_ders_acilisi_ders_acilisi_id",
                        column: x => x.ders_acilisi_id,
                        principalTable: "ders_acilisi",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sohbet_odasi_ders_hafta_ders_hafta_id",
                        column: x => x.ders_hafta_id,
                        principalTable: "ders_hafta",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sohbet_odasi_ders_ogretmen_ders_ogretmen_id",
                        column: x => x.ders_ogretmen_id,
                        principalTable: "ders_ogretmen",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sohbet_odasi_kullanici_olusturan_id",
                        column: x => x.olusturan_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sohbet_odasi_odev_calismasi_odev_calismasi_id",
                        column: x => x.odev_calismasi_id,
                        principalTable: "odev_calismasi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "teslim",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    odev_calismasi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    teslim_eden_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    icerik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    baglanti_adresi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    revizyon_numarasi = table.Column<int>(type: "int", nullable: false),
                    teslim_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    guncellenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    inceleyen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    inceleme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    inceleme_geri_bildirimi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teslim", x => x.id);
                    table.ForeignKey(
                        name: "FK_teslim_kullanici_inceleyen_id",
                        column: x => x.inceleyen_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_teslim_kullanici_teslim_eden_id",
                        column: x => x.teslim_eden_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_teslim_odev_calismasi_odev_calismasi_id",
                        column: x => x.odev_calismasi_id,
                        principalTable: "odev_calismasi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "mesaj",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sohbet_odasi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    gonderen_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    icerik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mesaj_turu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    yanitlanan_mesaj_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    duzenlenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    silinme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mesaj", x => x.id);
                    table.ForeignKey(
                        name: "FK_mesaj_kullanici_gonderen_id",
                        column: x => x.gonderen_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_mesaj_mesaj_yanitlanan_mesaj_id",
                        column: x => x.yanitlanan_mesaj_id,
                        principalTable: "mesaj",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_mesaj_sohbet_odasi_sohbet_odasi_id",
                        column: x => x.sohbet_odasi_id,
                        principalTable: "sohbet_odasi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "notlandirma",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    teslim_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    notlandiran_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    puan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    geri_bildirim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    yayinda_mi = table.Column<bool>(type: "bit", nullable: false),
                    notlandirma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    guncellenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notlandirma", x => x.id);
                    table.ForeignKey(
                        name: "FK_notlandirma_kullanici_notlandiran_id",
                        column: x => x.notlandiran_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_notlandirma_teslim_teslim_id",
                        column: x => x.teslim_id,
                        principalTable: "teslim",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "teslim_dosyasi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    teslim_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    dosya_adi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    dosya_adresi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dosya_boyutu = table.Column<long>(type: "bigint", nullable: false),
                    mime_turu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    yuklenme_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teslim_dosyasi", x => x.id);
                    table.ForeignKey(
                        name: "FK_teslim_dosyasi_teslim_teslim_id",
                        column: x => x.teslim_id,
                        principalTable: "teslim",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "mesaj_eki",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    mesaj_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    dosya_adi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    dosya_adresi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    mime_turu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    dosya_boyutu = table.Column<long>(type: "bigint", nullable: false),
                    olusturulma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mesaj_eki", x => x.id);
                    table.ForeignKey(
                        name: "FK_mesaj_eki_mesaj_mesaj_id",
                        column: x => x.mesaj_id,
                        principalTable: "mesaj",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "sohbet_uyesi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sohbet_odasi_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    kullanici_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    katilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ayrilma_zamani = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    son_okunan_mesaj_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    sessize_alindi_mi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sohbet_uyesi", x => x.id);
                    table.ForeignKey(
                        name: "FK_sohbet_uyesi_kullanici_kullanici_id",
                        column: x => x.kullanici_id,
                        principalTable: "kullanici",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sohbet_uyesi_mesaj_son_okunan_mesaj_id",
                        column: x => x.son_okunan_mesaj_id,
                        principalTable: "mesaj",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sohbet_uyesi_sohbet_odasi_sohbet_odasi_id",
                        column: x => x.sohbet_odasi_id,
                        principalTable: "sohbet_odasi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_bildirim_kullanici_id_okundu_mu_olusturulma_zamani",
                table: "bildirim",
                columns: new[] { "kullanici_id", "okundu_mu", "olusturulma_zamani" });

            migrationBuilder.CreateIndex(
                name: "IX_bolum_kod",
                table: "bolum",
                column: "kod",
                unique: true);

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
                name: "IX_ders_bolum_id_ders_kodu",
                table: "ders",
                columns: new[] { "bolum_id", "ders_kodu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ders_acilisi_akademik_donem_id",
                table: "ders_acilisi",
                column: "akademik_donem_id");

            migrationBuilder.CreateIndex(
                name: "IX_ders_acilisi_ders_id_akademik_donem_id_sube_kodu",
                table: "ders_acilisi",
                columns: new[] { "ders_id", "akademik_donem_id", "sube_kodu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ders_hafta_ders_acilisi_id_hafta_numarasi",
                table: "ders_hafta",
                columns: new[] { "ders_acilisi_id", "hafta_numarasi" },
                unique: true);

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
                name: "IX_ders_ogretmen_ders_acilisi_id",
                table: "ders_ogretmen",
                column: "ders_acilisi_id",
                unique: true,
                filter: "[asil_ogretmen_mi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogretmen_ders_acilisi_id_ogretmen_id",
                table: "ders_ogretmen",
                columns: new[] { "ders_acilisi_id", "ogretmen_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ders_ogretmen_ogretmen_id",
                table: "ders_ogretmen",
                column: "ogretmen_id");

            migrationBuilder.CreateIndex(
                name: "IX_egitim_kaynagi_ders_acilisi_id",
                table: "egitim_kaynagi",
                column: "ders_acilisi_id");

            migrationBuilder.CreateIndex(
                name: "IX_egitim_kaynagi_ders_hafta_id",
                table: "egitim_kaynagi",
                column: "ders_hafta_id");

            migrationBuilder.CreateIndex(
                name: "IX_egitim_kaynagi_yukleyen_id",
                table: "egitim_kaynagi",
                column: "yukleyen_id");

            migrationBuilder.CreateIndex(
                name: "IX_kullanici_eposta",
                table: "kullanici",
                column: "eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_kullanici_ogrenci_numarasi",
                table: "kullanici",
                column: "ogrenci_numarasi",
                unique: true,
                filter: "[ogrenci_numarasi] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_kullanici_rol_rol_id",
                table: "kullanici_rol",
                column: "rol_id");

            migrationBuilder.CreateIndex(
                name: "IX_mesaj_gonderen_id",
                table: "mesaj",
                column: "gonderen_id");

            migrationBuilder.CreateIndex(
                name: "IX_mesaj_sohbet_odasi_id_olusturulma_zamani",
                table: "mesaj",
                columns: new[] { "sohbet_odasi_id", "olusturulma_zamani" });

            migrationBuilder.CreateIndex(
                name: "IX_mesaj_yanitlanan_mesaj_id",
                table: "mesaj",
                column: "yanitlanan_mesaj_id");

            migrationBuilder.CreateIndex(
                name: "IX_mesaj_eki_mesaj_id",
                table: "mesaj_eki",
                column: "mesaj_id");

            migrationBuilder.CreateIndex(
                name: "IX_notlandirma_notlandiran_id",
                table: "notlandirma",
                column: "notlandiran_id");

            migrationBuilder.CreateIndex(
                name: "IX_notlandirma_teslim_id",
                table: "notlandirma",
                column: "teslim_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_odev_ders_acilisi_id",
                table: "odev",
                column: "ders_acilisi_id");

            migrationBuilder.CreateIndex(
                name: "IX_odev_ders_hafta_id",
                table: "odev",
                column: "ders_hafta_id");

            migrationBuilder.CreateIndex(
                name: "IX_odev_ders_ogretmen_id_ders_acilisi_id",
                table: "odev",
                columns: new[] { "ders_ogretmen_id", "ders_acilisi_id" });

            migrationBuilder.CreateIndex(
                name: "IX_odev_olusturan_id",
                table: "odev",
                column: "olusturan_id");

            migrationBuilder.CreateIndex(
                name: "IX_odev_calismasi_grup_id_odev_id",
                table: "odev_calismasi",
                columns: new[] { "grup_id", "odev_id" });

            migrationBuilder.CreateIndex(
                name: "IX_odev_calismasi_odev_id_grup_id",
                table: "odev_calismasi",
                columns: new[] { "odev_id", "grup_id" },
                unique: true,
                filter: "[grup_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_odev_calismasi_odev_id_ogrenci_id",
                table: "odev_calismasi",
                columns: new[] { "odev_id", "ogrenci_id" },
                unique: true,
                filter: "[ogrenci_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_odev_calismasi_ogrenci_id",
                table: "odev_calismasi",
                column: "ogrenci_id");

            migrationBuilder.CreateIndex(
                name: "IX_odev_grubu_odev_id",
                table: "odev_grubu",
                column: "odev_id");

            migrationBuilder.CreateIndex(
                name: "IX_odev_grup_uyesi_ogrenci_id",
                table: "odev_grup_uyesi",
                column: "ogrenci_id");

            migrationBuilder.CreateIndex(
                name: "IX_rol_ad",
                table: "rol",
                column: "ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_odasi_ders_acilisi_id",
                table: "sohbet_odasi",
                column: "ders_acilisi_id");

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_odasi_ders_hafta_id",
                table: "sohbet_odasi",
                column: "ders_hafta_id");

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_odasi_ders_ogretmen_id",
                table: "sohbet_odasi",
                column: "ders_ogretmen_id");

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_odasi_odev_calismasi_id",
                table: "sohbet_odasi",
                column: "odev_calismasi_id",
                unique: true,
                filter: "[odev_calismasi_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_odasi_olusturan_id",
                table: "sohbet_odasi",
                column: "olusturan_id");

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_uyesi_kullanici_id",
                table: "sohbet_uyesi",
                column: "kullanici_id");

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_uyesi_sohbet_odasi_id_kullanici_id",
                table: "sohbet_uyesi",
                columns: new[] { "sohbet_odasi_id", "kullanici_id" },
                unique: true,
                filter: "[ayrilma_zamani] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_sohbet_uyesi_son_okunan_mesaj_id",
                table: "sohbet_uyesi",
                column: "son_okunan_mesaj_id");

            migrationBuilder.CreateIndex(
                name: "IX_teslim_inceleyen_id",
                table: "teslim",
                column: "inceleyen_id");

            migrationBuilder.CreateIndex(
                name: "IX_teslim_odev_calismasi_id_revizyon_numarasi",
                table: "teslim",
                columns: new[] { "odev_calismasi_id", "revizyon_numarasi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_teslim_teslim_eden_id",
                table: "teslim",
                column: "teslim_eden_id");

            migrationBuilder.CreateIndex(
                name: "IX_teslim_dosyasi_teslim_id",
                table: "teslim_dosyasi",
                column: "teslim_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bildirim");

            migrationBuilder.DropTable(
                name: "bolum_kullanici");

            migrationBuilder.DropTable(
                name: "ders_katilim_talebi");

            migrationBuilder.DropTable(
                name: "ders_ogrenci");

            migrationBuilder.DropTable(
                name: "egitim_kaynagi");

            migrationBuilder.DropTable(
                name: "kullanici_rol");

            migrationBuilder.DropTable(
                name: "mesaj_eki");

            migrationBuilder.DropTable(
                name: "notlandirma");

            migrationBuilder.DropTable(
                name: "odev_grup_uyesi");

            migrationBuilder.DropTable(
                name: "sohbet_uyesi");

            migrationBuilder.DropTable(
                name: "teslim_dosyasi");

            migrationBuilder.DropTable(
                name: "rol");

            migrationBuilder.DropTable(
                name: "mesaj");

            migrationBuilder.DropTable(
                name: "teslim");

            migrationBuilder.DropTable(
                name: "sohbet_odasi");

            migrationBuilder.DropTable(
                name: "odev_calismasi");

            migrationBuilder.DropTable(
                name: "odev_grubu");

            migrationBuilder.DropTable(
                name: "odev");

            migrationBuilder.DropTable(
                name: "ders_hafta");

            migrationBuilder.DropTable(
                name: "ders_ogretmen");

            migrationBuilder.DropTable(
                name: "ders_acilisi");

            migrationBuilder.DropTable(
                name: "kullanici");

            migrationBuilder.DropTable(
                name: "akademik_donem");

            migrationBuilder.DropTable(
                name: "ders");

            migrationBuilder.DropTable(
                name: "bolum");
        }
    }
}
