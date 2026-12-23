namespace Domain.Exceptions.Semester;

public class SemesterNotFoundException(Guid id) : NotFoundException($"'{id}' kimlikli dönem bulunamadı.");
