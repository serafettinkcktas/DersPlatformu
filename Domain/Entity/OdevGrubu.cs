namespace Domain.Entity;

public class OdevGrubu
{
    public Guid Id { get; set; }
    public Guid OdevId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public Odev Odev { get; set; } = null!;
    public ICollection<OdevGrupUyesi> Uyeler { get; set; } = new List<OdevGrupUyesi>();
}
