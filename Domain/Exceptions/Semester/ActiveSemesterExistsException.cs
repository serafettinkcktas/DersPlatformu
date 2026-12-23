namespace Domain.Exceptions.Semester;

public class ActiveSemesterExistsException(Guid donemId, string donemAdi)
    : ConflictException($"Zaten açık bir dönem var: {donemAdi}. Yeni dönem açmadan önce bu dönemi kapatın.")
{
    public Guid donemId { get; } = donemId;
    public string donemAdi { get; } = donemAdi;
}
