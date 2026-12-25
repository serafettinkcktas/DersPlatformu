namespace Domain.Exceptions.User;

public class EmailExistsException(string eposta) : ConflictException($"Bu e-posta adresi zaten kayıtlı: {eposta}");
