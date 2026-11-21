using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Department.GetByFacultyId;

public class GetDepartmentsByFacultyIdHandler(IDepartmentRepository repository) : IRequestHandler<GetDepartmentsByFacultyIdRequest,GetDepartmentsByFacultyIdResponse>
{
    public async Task<GetDepartmentsByFacultyIdResponse> Handle(GetDepartmentsByFacultyIdRequest request, CancellationToken cancellationToken)
    {
        GetDepartmentsByFacultyIdResponse response = new GetDepartmentsByFacultyIdResponse();
        var departments = await repository.GetDepartmentsByFacultyIdAsync(request.FacultyId, cancellationToken); 
        response.Departments = departments;
        return response;
    }
}