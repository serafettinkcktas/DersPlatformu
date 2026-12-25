using Domain.Entity;

namespace Application.Abstractions.Security;

public interface ITokenService
{
    AccessToken CreateToken(Kullanici kullanici);
}
