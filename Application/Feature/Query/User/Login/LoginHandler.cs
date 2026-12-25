using Application.Abstractions.Security;
using Domain.Exceptions.User;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.User.Login;

public sealed class LoginHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService)
    : IRequestHandler<LoginRequest, LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var eposta = request.Eposta?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(eposta) || string.IsNullOrEmpty(request.Parola))
            throw new InvalidLoginException();

        var kullanici = await userRepository.GetByEmailAsync(eposta, cancellationToken);
        if (kullanici is null || !kullanici.AktifMi || !passwordHasher.Verify(kullanici.SifreHash, request.Parola))
            throw new InvalidLoginException();

        var token = tokenService.CreateToken(kullanici);
        return new LoginResponse(token.Token, token.GecerlilikSonu, new LoginUserDto(
            kullanici.Id,
            kullanici.Ad,
            kullanici.Soyad,
            kullanici.Eposta,
            kullanici.Rol.ToString(),
            kullanici.BolumId,
            kullanici.Bolum?.Ad,
            kullanici.OgrenciNumarasi));
    }
}
