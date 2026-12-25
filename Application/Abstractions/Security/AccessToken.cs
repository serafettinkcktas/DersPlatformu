namespace Application.Abstractions.Security;

public sealed record AccessToken(string Token, DateTimeOffset GecerlilikSonu);
