namespace Domain.Exceptions.Department;

public class DepartmentNameExistsException(string bolumAd, Guid bolumId) 
    : ConflictException($"Sectiginiz fakultede bu isimle kayitli bir bolum bulunmaktadir.")
{
    public Guid bolumId { get; set; } = bolumId;
    public string bolumAdi { get; set; } = bolumAd;
}