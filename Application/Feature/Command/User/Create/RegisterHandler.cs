using System.Net.Mail;
using Application.Abstractions.Persistence;
using Application.Abstractions.Security;
using AutoMapper;
using Domain.Entity;
using Domain.Enum;
using Domain.Exceptions.User;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.User.Create;

public sealed class RegisterHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IMapper mapper)
    : IRequestHandler<RegisterRequest, RegisterResponse>
{
    public async Task<RegisterResponse> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        var ad = request.Ad?.Trim() ?? string.Empty;
        var soyad = request.Soyad?.Trim() ?? string.Empty;
        var eposta = request.Eposta?.Trim().ToLowerInvariant() ?? string.Empty;
        // bos numara NULL kaydediliyor yoksa tekil indekse takilir
        var ogrenciNumarasi = string.IsNullOrWhiteSpace(request.OgrenciNumarasi)
            ? null
            : request.OgrenciNumarasi.Trim();

        CheckFields(ad, soyad, eposta, request.Parola, ogrenciNumarasi);

        await CheckExistsAsync(eposta, ogrenciNumarasi, cancellationToken);

        Kullanici kullanici = mapper.Map<Kullanici>(request);
        kullanici.Ad = ad;
        kullanici.Soyad = soyad;
        kullanici.Eposta = eposta;
        kullanici.OgrenciNumarasi = ogrenciNumarasi;
        kullanici.SifreHash = passwordHasher.Hash(request.Parola);
        kullanici.Rol = Rol.OGRENCI;
        kullanici.OlusturulmaZamani = DateTimeOffset.UtcNow;
        kullanici.GuncellenmeZamani = kullanici.OlusturulmaZamani;

        userRepository.Add(kullanici, cancellationToken);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            // ayni anda gelen diger kayit once yazdiysa tekil indeks hata verir, 500 yerine 409 donsun
            await CheckExistsAsync(eposta, ogrenciNumarasi, cancellationToken);
            throw;
        }

        return new();
    }

    private static void CheckFields(string ad, string soyad, string eposta, string parola, string ogrenciNumarasi)
    {
        // uzunluk sinirlari KullaniciConfiguration ile ayni
        if (ad.Length == 0 || ad.Length > 100)
            throw new InvalidRegisterException("Ad boş olamaz ve en fazla 100 karakter olabilir.");
        if (soyad.Length == 0 || soyad.Length > 100)
            throw new InvalidRegisterException("Soyad boş olamaz ve en fazla 100 karakter olabilir.");
        if (eposta.Length > 255 || !MailAddress.TryCreate(eposta, out var adres) || adres.Address != eposta)
            throw new InvalidRegisterException("Geçerli bir e-posta adresi girin.");
        if (parola is null || parola.Length < 8)
            throw new InvalidRegisterException("Parola en az 8 karakter olmalıdır.");
        if (ogrenciNumarasi?.Length > 30)
            throw new InvalidRegisterException("Öğrenci numarası en fazla 30 karakter olabilir.");
    }

    private async Task CheckExistsAsync(string eposta, string ogrenciNumarasi, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByEmailAsync(eposta, cancellationToken))
            throw new EmailExistsException(eposta);
        if (ogrenciNumarasi is not null &&
            await userRepository.ExistsByStudentNumberAsync(ogrenciNumarasi, cancellationToken))
            throw new StudentNumberExistsException(ogrenciNumarasi);
    }
}
