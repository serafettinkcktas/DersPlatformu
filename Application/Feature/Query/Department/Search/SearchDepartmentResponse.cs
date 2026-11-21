using Application.Feature.Query.Dto;

namespace Application.Feature.Query.Department.Search;

public sealed record SearchDepartmentResponse(List<DepartmentDto> Departments);