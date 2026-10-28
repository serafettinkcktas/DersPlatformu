#nullable enable
using MediatR;

namespace Application.Feature.Command.User.Create;

public sealed class RegisterRequest : IRequest<RegisterResponse>
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string Parola { get; set; } = string.Empty;
    public Guid BolumId { get; set; }
    public string? OgrenciNumarasi { get; set; }  = string.Empty;
}