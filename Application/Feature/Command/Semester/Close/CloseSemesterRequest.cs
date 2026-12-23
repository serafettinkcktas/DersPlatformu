using MediatR;

namespace Application.Feature.Command.Semester.Close;

public sealed record CloseSemesterRequest(Guid Id) : IRequest<CloseSemesterResponse>;
