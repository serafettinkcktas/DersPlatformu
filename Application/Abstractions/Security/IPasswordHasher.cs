namespace Application.Abstractions.Security;

public interface IPasswordHasher
{
    string Hash(string parola);
    bool Verify(string sifreHash, string parola);
}
