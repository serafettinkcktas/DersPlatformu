namespace Domain.Entity;

public class SohbetUyesi
{
    public Guid Id { get; set; }
    public Guid SohbetOdasiId { get; set; }
    public Guid KullaniciId { get; set; }
    public DateTimeOffset KatilmaZamani { get; set; }
    public DateTimeOffset? AyrilmaZamani { get; set; }
    public Guid? SonOkunanMesajId { get; set; }
    public bool SessizeAlindiMi { get; set; }
    public SohbetOdasi SohbetOdasi { get; set; } = null!;
    public Kullanici Kullanici { get; set; } = null!;
    public Mesaj? SonOkunanMesaj { get; set; }
}
