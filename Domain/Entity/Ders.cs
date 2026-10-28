namespace Domain.Entity;

public class Ders
{
    public Guid Id { get; set; }
    public Guid BolumId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public int? Kredi { get; set; }
    public bool AktifMi { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public Bolum Bolum { get; set; } = null!;
}
