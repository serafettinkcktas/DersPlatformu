using Domain.Enum;

namespace Domain.Entity;

public class Mesaj
{
    public Guid Id { get; set; }
    public Guid SohbetOdasiId { get; set; }
    public Guid GonderenId { get; set; }
    public string? Icerik { get; set; }
    public MesajTuru MesajTuru { get; set; }
    public Guid? YanitlananMesajId { get; set; }
    public DateTimeOffset OlusturulmaZamani { get; set; }
    public DateTimeOffset? DuzenlenmeZamani { get; set; }
    public DateTimeOffset? SilinmeZamani { get; set; }
    public SohbetOdasi SohbetOdasi { get; set; } = null!;
    public Kullanici Gonderen { get; set; } = null!;
    public Mesaj? YanitlananMesaj { get; set; }
    public ICollection<MesajEki> Ekler { get; set; } = new List<MesajEki>();
}
