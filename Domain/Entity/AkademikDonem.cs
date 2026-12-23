using Domain.Enum;

namespace Domain.Entity;

public class AkademikDonem
{
    public Guid Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly? BitisTarihi { get; set; }
    public DonemDurumu Durum { get; set; }   // dönem sürüyor mu / kapandı mı
    public bool AktifMi { get; set; }        // false = silindi (soft delete)
}
