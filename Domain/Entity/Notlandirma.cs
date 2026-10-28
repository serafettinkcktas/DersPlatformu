namespace Domain.Entity;

public class Notlandirma
{
    public Guid Id { get; set; }
    public Guid TeslimId { get; set; }
    public Guid NotlandiranId { get; set; }
    public decimal? Puan { get; set; }
    public string? GeriBildirim { get; set; }
    public bool YayindaMi { get; set; }
    public DateTimeOffset NotlandirmaZamani { get; set; }
    public DateTimeOffset GuncellenmeZamani { get; set; }
    public Teslim Teslim { get; set; } = null!;
    public Kullanici NotlandiranKullanici { get; set; } = null!;
}
