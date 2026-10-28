using Domain.Enum;

namespace Domain.Entity;

public class SohbetOdasi
{
    public Guid Id { get; set; }
    public Guid? DersAcilisiId { get; set; }
    public Guid? DersModulId { get; set; }
    public Guid? OdevCalismasiId { get; set; }
    public Guid? DersOgretmenId { get; set; }
    public SohbetTuru SohbetTuru { get; set; }
    public string? Ad { get; set; }
    public Guid OlusturanId { get; set; }
    public bool AktifMi { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public DersAcilisi? DersAcilisi { get; set; }
    public DersModul? DersModul { get; set; }
    public OdevCalismasi? OdevCalismasi { get; set; }
    public DersKatilimci? DersOgretmen { get; set; }
    public Kullanici OlusturanKullanici { get; set; } = null!;
    public ICollection<SohbetUyesi> Uyeler { get; set; } = new List<SohbetUyesi>();
    public ICollection<Mesaj> Mesajlar { get; set; } = new List<Mesaj>();
}
