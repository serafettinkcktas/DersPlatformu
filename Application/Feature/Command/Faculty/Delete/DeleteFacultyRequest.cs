using MediatR;

namespace Application.Feature.Command.Faculty.Delete;

public sealed record DeleteFacultyRequest(Guid Id) :  IRequest<DeleteFacultyResponse>;