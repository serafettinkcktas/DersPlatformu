namespace Domain.Entity;

public class AkademikDonem
{
    public Guid Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly? BitisTarihi { get; set; }
    public bool AktifMi { get; set; }
}
