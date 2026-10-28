using Domain.Enum;

namespace Domain.Entity;

public class OdevCalismasi
{
    public Guid Id { get; set; }
    public Guid OdevId { get; set; }
    public Guid? OgrenciId { get; set; }
    public Guid? GrupId { get; set; }
    public OdevCalismaDurumu Durum { get; set; }
    public DateTimeOffset GorevlendirilmeZamani { get; set; }
    public DateTimeOffset GuncellenmeZamani { get; set; }
    public DateTimeOffset? TamamlanmaZamani { get; set; }
    public byte[] SatirSurumu { get; set; } = Array.Empty<byte>();
    public Odev Odev { get; set; } = null!;
    public Kullanici? Ogrenci { get; set; }
    public OdevGrubu? Grup { get; set; }
    public ICollection<Teslim> Teslimler { get; set; } = new List<Teslim>();
    public SohbetOdasi? SohbetOdasi { get; set; }
}
