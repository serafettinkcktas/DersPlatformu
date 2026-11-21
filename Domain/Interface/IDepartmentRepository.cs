using Domain.Entity;

namespace Domain.Interface;

public interface IDepartmentRepository
{
    void Add (Bolum bolum, CancellationToken cancellationToken =  default);
    Task<List<Bolum>> GetAllAsync (CancellationToken cancellationToken = default);
    Task<Bolum?> GetByIdAsync(Guid bolumId, CancellationToken cancellationToken = default);
    Task<List<Bolum>> SearchByNameAsync(string? aranan, CancellationToken cancellationToken = default);
    Task<Bolum?> ExistsByNameAsync( Guid facultyId,string departmentName, CancellationToken cancellationToken = default);
    Task Update(Bolum bolum, CancellationToken cancellationToken = default);
    Task Delete(Bolum bolum, CancellationToken cancellationToken = default);
    Task<List<Bolum>> GetDepartmentsByFacultyIdAsync(Guid facultyId, CancellationToken cancellationToken = default);
}