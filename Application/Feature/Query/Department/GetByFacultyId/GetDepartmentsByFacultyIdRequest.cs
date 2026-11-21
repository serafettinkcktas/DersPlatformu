using MediatR;

namespace Application.Feature.Query.Department.GetByFacultyId;

public sealed record GetDepartmentsByFacultyIdRequest(Guid FacultyId) : IRequest<GetDepartmentsByFacultyIdResponse>;

