namespace Application.Feature.Query.User.Login;

public sealed record LoginUserDto(
    Guid Id,
    string Ad,
    string Soyad,
    string Eposta,
    string Rol,
    Guid? BolumId,
    string BolumAdi,
    string OgrenciNumarasi);
