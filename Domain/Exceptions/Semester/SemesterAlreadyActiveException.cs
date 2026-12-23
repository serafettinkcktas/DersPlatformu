namespace Domain.Exceptions.Semester;

public class SemesterAlreadyActiveException(string ad) : ConflictException($"Bu dönem zaten açık: {ad}");
