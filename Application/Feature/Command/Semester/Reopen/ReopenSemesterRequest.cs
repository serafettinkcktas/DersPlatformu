using MediatR;

namespace Application.Feature.Command.Semester.Reopen;

public sealed record ReopenSemesterRequest(Guid Id) : IRequest<ReopenSemesterResponse>;
