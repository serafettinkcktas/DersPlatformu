namespace Domain.Entity;

public class Bolum
{
    public Guid Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Kod { get; set; } = string.Empty;
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public Guid FakulteId { get; set; }
    public Fakulte Fakulte { get; set; } = null!;
}
