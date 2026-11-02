using Application.Abstractions.Persistence;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Faculty.Search;

public sealed class SearchFacultyHandler(IFacultyRepository repository): IRequestHandler<SearchFacultyRequest, SearchFacultyResponse>
{
    public async Task<SearchFacultyResponse> Handle(SearchFacultyRequest request, CancellationToken cancellationToken)
    {
        var faculties = await repository.SearchByNameAsync(request.Query, cancellationToken);
        var dtos = faculties.Select(f => new FacultyDto(f.Id, f.Ad)).ToList();
        return new SearchFacultyResponse(dtos);
    }
}