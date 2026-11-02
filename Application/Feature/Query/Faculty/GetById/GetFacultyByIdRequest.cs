using MediatR;

namespace Application.Feature.Query.Faculty.GetById;

public sealed record GetFacultyByIdRequest(Guid Id) : IRequest<GetFacultyByIdResponse>;
