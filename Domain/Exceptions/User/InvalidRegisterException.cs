namespace Domain.Exceptions.User;

public class InvalidRegisterException(string message) : DomainException(message);
