namespace Domain.Entity;

public class OdevGrupUyesi
{
    public Guid GrupId { get; set; }
    public Guid OgrenciId { get; set; }
    public DateTimeOffset KatilmaZamani { get; set; }
    public OdevGrubu Grup { get; set; } = null!;
    public Kullanici Ogrenci { get; set; } = null!;
}
