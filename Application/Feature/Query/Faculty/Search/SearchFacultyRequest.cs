#nullable enable
using MediatR;

namespace Application.Feature.Query.Faculty.Search;

public sealed record SearchFacultyRequest(string? Query) : IRequest<SearchFacultyResponse>;
