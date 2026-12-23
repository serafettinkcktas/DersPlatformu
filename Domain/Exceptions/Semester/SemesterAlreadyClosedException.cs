namespace Domain.Exceptions.Semester;

public class SemesterAlreadyClosedException(string ad) : ConflictException($"Bu dönem zaten kapalı: {ad}");
