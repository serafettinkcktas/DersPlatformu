namespace Application.Feature.Query.Faculty.Search;

public sealed record SearchFacultyResponse(IReadOnlyList<FacultyDto> Faculties);