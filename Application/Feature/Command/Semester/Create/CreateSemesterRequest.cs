#nullable enable
using MediatR;

namespace Application.Feature.Command.Semester.Create;

public sealed record CreateSemesterRequest(string? Name, DateOnly StartDate, DateOnly EndDate) 
    : IRequest<CreateSemesterResponse>;