namespace Domain.Exceptions.Semester;

public class SemesterEndDateInvalidException(DateOnly baslangic, DateOnly bitis)
    : DomainException($"Dönem bitiş tarihi ({bitis:dd.MM.yyyy}) başlangıç tarihinden ({baslangic:dd.MM.yyyy}) sonra olmalıdır.");
