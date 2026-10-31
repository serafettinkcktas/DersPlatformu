using MediatR;

namespace Application.Feature.Command.Faculty.Create;

public sealed record CreateFacultyRequest : IRequest<CreateFacultyResponse>
{
    public string Ad { get; set; }
    public Guid? FakulteYoneticiId { get; set; }
}