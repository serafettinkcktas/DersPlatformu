namespace Domain.Entity;

public class TeslimDosyasi
{
    public Guid Id { get; set; }
    public Guid TeslimId { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public string DosyaAdresi { get; set; } = string.Empty;
    public long DosyaBoyutu { get; set; }
    public string MimeTuru { get; set; } = string.Empty;
    public DateTimeOffset YuklenmeZamani { get; set; }
    public Teslim Teslim { get; set; } = null!;
}
