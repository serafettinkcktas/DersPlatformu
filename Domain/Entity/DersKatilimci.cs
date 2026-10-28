using Domain.Enum;

namespace Domain.Entity;

public class DersKatilimci
{
    public Guid Id { get; set; }
    public Guid KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public DersKatilimciRolu KatilimciRolu { get; set; }
    public Guid DersAcilisiId { get; set; }
    public DateTimeOffset KayitZamani { get; set; } 
    public OgrenciDurumu? OgrenciDurumu { get; set; }
    public DateTimeOffset? CikarilmaZamani { get; set; }
    public Guid? CikaranId { get; set; } 
    public Kullanici? CikaranKullanici { get; set; }
    public DersAcilisi DersAcilisi { get; set; } = null!;
}
