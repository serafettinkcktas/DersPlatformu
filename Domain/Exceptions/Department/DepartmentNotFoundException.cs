namespace Domain.Exceptions.Department;

public class DepartmentNotFoundException : NotFoundException
{
    public DepartmentNotFoundException(Guid id) 
        : base($"{id} kimlikli bolum bulunamadi.") { }
    public DepartmentNotFoundException(string ad)
        : base($"{ad} adinda bolum bulunamadi.") { }
}
