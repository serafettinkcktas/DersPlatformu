using Application.Abstractions.Persistence;
using Application.Abstractions.Security;
using Domain.Entity;
using Domain.Enum;
using Domain.Exceptions.User;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.User.CreateAdmin;

public sealed class CreateAdminHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher)
    : IRequestHandler<CreateAdminRequest, CreateAdminResponse>
{
    public async Task<CreateAdminResponse> Handle(CreateAdminRequest request, CancellationToken cancellationToken)
    {
        // ayarlar istege bagli, biri bile eksikse yonetici olusturmadan geciyoruz
        if (string.IsNullOrWhiteSpace(request.Ad) || string.IsNullOrWhiteSpace(request.Soyad) ||
            string.IsNullOrWhiteSpace(request.Eposta) || string.IsNullOrWhiteSpace(request.Parola))
            return new CreateAdminResponse(false);

        if (await userRepository.ExistsByRoleAsync(Rol.YONETICI, cancellationToken))
            return new CreateAdminResponse(false);

        var eposta = request.Eposta.Trim().ToLowerInvariant();
        if (await userRepository.ExistsByEmailAsync(eposta, cancellationToken))
            throw new EmailExistsException(eposta);

        var kullanici = new Kullanici
        {
            Id = Guid.NewGuid(),
            Ad = request.Ad.Trim(),
            Soyad = request.Soyad.Trim(),
            Eposta = eposta,
            SifreHash = passwordHasher.Hash(request.Parola),
            Rol = Rol.YONETICI,
            AktifMi = true,
            OlusturulmaZamani = DateTimeOffset.UtcNow,
            GuncellenmeZamani = DateTimeOffset.UtcNow
        };
        userRepository.Add(kullanici, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new CreateAdminResponse(true);
    }
}
