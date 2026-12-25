using Application.Abstractions.Security;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    // microsoft un hazir hasher i, PBKDF2 kullaniyor ve her parolaya rastgele tuz ekliyor
    private readonly PasswordHasher<Kullanici> _hasher = new();

    public string Hash(string parola)
    {
        return _hasher.HashPassword(null!, parola);
    }

    public bool Verify(string sifreHash, string parola)
    {
        return _hasher.VerifyHashedPassword(null!, sifreHash, parola) != PasswordVerificationResult.Failed;
    }
}
