namespace Application.Feature.Query.Semester.GetAll;

public sealed record GetAllSemestersResponse(IReadOnlyList<SemesterDto> Semesters);
