namespace Domain.Entity;

public class DersModul
{
    public Guid Id { get; set; }
    public Guid DersAcilisiId { get; set; }
    public int Sira { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public bool YayindaMi { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public DersAcilisi DersAcilisi { get; set; } = null!;
}
