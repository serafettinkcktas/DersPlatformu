using MediatR;

namespace Application.Feature.Command.Department.Create;

public sealed record CreateDepartmentRequest : IRequest<CreateDepartmentResponse>
{
    public string Ad { get; set; } = string.Empty;
    public Guid FakulteId { get; set; }
    public Guid? BolumYoneticiId { get; set; }
}