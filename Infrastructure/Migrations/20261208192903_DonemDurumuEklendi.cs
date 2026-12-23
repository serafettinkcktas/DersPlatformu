using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DonemDurumuEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "durum",
                table: "akademik_donem",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            // Mevcut kayıtlar boş enum ile kalmasın: eskiden aktif_mi = dönem açık demekti
            migrationBuilder.Sql(
                "UPDATE akademik_donem SET durum = CASE WHEN aktif_mi = 1 THEN N'AKTIF' ELSE N'KAPANDI' END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "durum",
                table: "akademik_donem");
        }
    }
}
