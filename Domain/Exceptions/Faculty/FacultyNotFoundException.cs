namespace Domain.Exceptions.Faculty;

public class FacultyNotFoundException : NotFoundException
{
    public FacultyNotFoundException(Guid id)
        : base($"'{id}' kimlikli fakülte bulunamadı.") { }

    public FacultyNotFoundException(string ad)
        : base($"'{ad}' adında fakülte bulunamadı.") { }
}