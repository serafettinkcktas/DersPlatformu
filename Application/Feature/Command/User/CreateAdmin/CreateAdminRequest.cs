using MediatR;

namespace Application.Feature.Command.User.CreateAdmin;

// record degil class cunku record un ToString i parolayi da yazdirir
public sealed class CreateAdminRequest : IRequest<CreateAdminResponse>
{
    public string Ad { get; set; }
    public string Soyad { get; set; }
    public string Eposta { get; set; }
    public string Parola { get; set; }
}
