namespace Domain.Exceptions.Faculty;

public class FacultyNameExistsException(string ad) : ConflictException($"Bu isimle kayitli bir fakulte bulunmaktadir. : {ad} ");