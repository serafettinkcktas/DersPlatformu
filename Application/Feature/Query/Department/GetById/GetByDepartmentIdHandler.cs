using Application.Feature.Query.Dto;
using Domain.Exceptions.Department;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Department.GetById;

public class GetByDepartmentIdHandler(IDepartmentRepository repository) : IRequestHandler<GetByDepartmentIdRequest,GetByDepartmentIdResponse>
{
    public async Task<GetByDepartmentIdResponse> Handle(GetByDepartmentIdRequest request, CancellationToken cancellationToken)
    {
        var department = await repository.GetByIdAsync(request.id, cancellationToken);
        if (department == null)
            throw new DepartmentNotFoundException(request.id);
        return new GetByDepartmentIdResponse(new DepartmentDto(department.Id,department.Ad));
    }
}