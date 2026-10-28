namespace Domain.Entity;

public class MesajEki
{
    public Guid Id { get; set; }
    public Guid MesajId { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public string DosyaAdresi { get; set; } = string.Empty;
    public string MimeTuru { get; set; } = string.Empty;
    public long DosyaBoyutu { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public Mesaj Mesaj { get; set; } = null!;
}
