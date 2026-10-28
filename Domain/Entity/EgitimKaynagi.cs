using Domain.Enum;

namespace Domain.Entity;

public class EgitimKaynagi
{
    public Guid Id { get; set; }
    public Guid DersAcilisiId { get; set; }
    public Guid? DersModulId { get; set; }
    public Guid YukleyenId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public KaynakTuru KaynakTuru { get; set; }
    public string? DosyaAdresi { get; set; }
    public string? HariciAdres { get; set; }
    public string? DosyaAdi { get; set; }
    public long? DosyaBoyutu { get; set; }
    public string? MimeTuru { get; set; }
    public bool YayindaMi { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public DateTimeOffset GuncellenmeZamani { get; set; }
    public DersAcilisi DersAcilisi { get; set; } = null!;
    public DersModul? DersModul { get; set; }
    public Kullanici YukleyenKullanici { get; set; } = null!;
}
