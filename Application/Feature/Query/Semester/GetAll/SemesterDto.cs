namespace Application.Feature.Query.Semester.GetAll;

public sealed record SemesterDto(Guid Id, string Ad, DateOnly BaslangicTarihi, DateOnly? BitisTarihi, string Durum);
