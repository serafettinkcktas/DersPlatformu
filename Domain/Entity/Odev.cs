using Domain.Enum;

namespace Domain.Entity;

public class Odev
{
    public Guid Id { get; set; }
    public Guid DersAcilisiId { get; set; }
    public Guid DersOgretmenId { get; set; }
    public Guid? DersModulId { get; set; }
    public Guid OlusturanId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public OdevTuru OdevTuru { get; set; }
    public TeslimTuru TeslimTuru { get; set; }
    public CalismaTuru CalismaTuru { get; set; }
    public DateTimeOffset BaslangicZamani { get; set; }
    public DateTimeOffset SonTeslimZamani { get; set; }
    public bool GecTeslimeIzinVer { get; set; }
    public bool NotlandirmaAktifMi { get; set; }
    public decimal? EnYuksekPuan { get; set; }
    public OdevDurumu Durum { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public DateTimeOffset GuncellenmeZamani { get; set; }
    public DersAcilisi DersAcilisi { get; set; } = null!;
    public DersKatilimci DersOgretmen { get; set; } = null!;
    public DersModul? DersModul { get; set; }
    public Kullanici OlusturanKullanici { get; set; } = null!;
}
