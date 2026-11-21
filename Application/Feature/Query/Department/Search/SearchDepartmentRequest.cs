using MediatR;

namespace Application.Feature.Query.Department.Search;

public record SearchDepartmentRequest(string Query): IRequest<SearchDepartmentResponse>;