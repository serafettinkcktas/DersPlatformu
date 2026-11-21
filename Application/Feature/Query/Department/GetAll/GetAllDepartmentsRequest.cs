#nullable enable
using MediatR;

namespace Application.Feature.Query.Department.GetAll;

public record GetAllDepartmentsRequest(): IRequest<GetAllDepartmentsResponse>;