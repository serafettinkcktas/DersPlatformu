namespace Domain.Exceptions.Faculty;

public class FacultyNameExistsException(string message) : ConflictException(message);