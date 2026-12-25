using MediatR;

namespace Application.Feature.Query.User.Login;

public class LoginRequest : IRequest<LoginResponse>
{
    public string Eposta { get; set; } = string.Empty;
    public string Parola { get; set; } = string.Empty;
}
