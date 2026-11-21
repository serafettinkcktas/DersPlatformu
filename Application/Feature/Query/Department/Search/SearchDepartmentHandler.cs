using Application.Feature.Query.Dto;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Department.Search;

public class SearchDepartmentHandler(IDepartmentRepository repository) : IRequestHandler<SearchDepartmentRequest,SearchDepartmentResponse>
{
    public async Task<SearchDepartmentResponse> Handle(SearchDepartmentRequest request, CancellationToken cancellationToken)
    {
        var response = await repository.SearchByNameAsync(request.Query, cancellationToken);
        var departments = response.Select(d => new DepartmentDto(d.Id, d.Ad)).ToList();
        return new SearchDepartmentResponse(departments);
    }
}