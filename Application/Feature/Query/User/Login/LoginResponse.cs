namespace Application.Feature.Query.User.Login;

public sealed record LoginResponse(string Token, DateTimeOffset GecerlilikSonu, LoginUserDto Kullanici);
