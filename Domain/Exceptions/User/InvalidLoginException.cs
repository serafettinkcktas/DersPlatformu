namespace Domain.Exceptions.User;

// kullanici yok, parola yanlis, hesap pasif hepsinde ayni mesaj donuyor ki hangisi oldugu anlasilmasin
public class InvalidLoginException() : UnauthorizedException("E-posta veya şifre hatalı.");
