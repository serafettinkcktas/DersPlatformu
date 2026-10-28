using Domain.Enum;

namespace Domain.Entity;

public class Kullanici
{
    public Guid Id { get; set; }  = Guid.NewGuid();
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public string? OgrenciNumarasi { get; set; }
    public Guid BolumId { get; set; }
    public Rol Rol { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTimeOffset OlusturulmaZamani { get; set; } = DateTime.Now;
    public DateTimeOffset GuncellenmeZamani { get; set; } = DateTime.Now;
    public Bolum Bolum { get; set; } = null!;
}
