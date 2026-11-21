using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Department.GetAll;

public class GetAllDepartmentsHandler(IDepartmentRepository repository) : IRequestHandler<GetAllDepartmentsRequest,GetAllDepartmentsResponse>
{
    public async Task<GetAllDepartmentsResponse> Handle(GetAllDepartmentsRequest request, CancellationToken cancellationToken)
    {
        GetAllDepartmentsResponse response = new GetAllDepartmentsResponse();
        var departments= await repository.GetAllAsync(cancellationToken);
        foreach (var department in departments)
        {
            response.Departments.Add(department);
        }
        return response;
    }
}