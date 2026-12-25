using System.Security.Claims;
using System.Text;
using Application.Abstractions.Security;
using Domain.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Security;

public class TokenService(IConfiguration configuration) : ITokenService
{
    public AccessToken CreateToken(Kullanici kullanici)
    {
        var gecerlilikSonu = DateTimeOffset.UtcNow.AddHours(configuration.GetValue("Jwt:SureSaat", 8));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", kullanici.Id.ToString()),
                new Claim("email", kullanici.Eposta),
                new Claim("role", kullanici.Rol.ToString())
            }),
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"],
            Expires = gecerlilikSonu.UtcDateTime,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), gecerlilikSonu);
    }
}
