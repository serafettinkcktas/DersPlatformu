using Domain.Enum;

namespace Domain.Entity;

public class Bildirim
{
    public Guid Id { get; set; }
    public Guid KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public BildirimTuru BildirimTuru { get; set; }
    public Guid? IlgiliKayitId { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public DateTimeOffset? OkunmaZamani { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
}
