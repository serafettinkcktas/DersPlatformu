namespace Domain.Exceptions.User;

public class StudentNumberExistsException(string ogrenciNumarasi)
    : ConflictException($"Bu öğrenci numarası zaten kayıtlı: {ogrenciNumarasi}");
