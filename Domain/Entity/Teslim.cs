using Domain.Enum;

namespace Domain.Entity;

public class Teslim
{
    public Guid Id { get; set; }
    public Guid OdevCalismasiId { get; set; }
    public Guid TeslimEdenId { get; set; }
    public string? Icerik { get; set; }
    public string? BaglantiAdresi { get; set; }
    public TeslimDurumu Durum { get; set; }
    public int RevizyonNumarasi { get; set; }
    public DateTimeOffset? TeslimZamani { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public DateTimeOffset GuncellenmeZamani { get; set; }
    public Guid? InceleyenId { get; set; }
    public DateTimeOffset? IncelemeZamani { get; set; }
    public string? IncelemeGeriBildirimi { get; set; }
    public OdevCalismasi OdevCalismasi { get; set; } = null!;
    public Kullanici TeslimEdenKullanici { get; set; } = null!;
    public Kullanici? InceleyenKullanici { get; set; }
    public Notlandirma? Notlandirma { get; set; }
    public ICollection<TeslimDosyasi> Dosyalar { get; set; } = new List<TeslimDosyasi>();
}
