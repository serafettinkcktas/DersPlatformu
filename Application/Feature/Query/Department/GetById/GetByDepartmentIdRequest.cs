using MediatR;

namespace Application.Feature.Query.Department.GetById;

public sealed record GetByDepartmentIdRequest(Guid id) : IRequest<GetByDepartmentIdResponse>;