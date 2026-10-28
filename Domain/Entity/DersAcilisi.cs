using Domain.Enum;

namespace Domain.Entity;

public class DersAcilisi
{
    public Guid Id { get; set; }
    public Guid DersId { get; set; }
    public Guid AkademikDonemId { get; set; }
    public string SubeKodu { get; set; } = string.Empty;
    public int? Kontenjan { get; set; }
    public DersAcilisDurumu Durum { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public Ders Ders { get; set; } = null!;
    public AkademikDonem AkademikDonem { get; set; } = null!;
}
