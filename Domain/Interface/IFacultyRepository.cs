using Domain.Entity;

namespace Domain.Interface;

public interface IFacultyRepository
{
    Task Add (Fakulte fakulte, CancellationToken cancellationToken =  default);
    Task<List<Fakulte>> GetAllAsync (CancellationToken cancellationToken = default);
    Task<Fakulte?> GetByIdAsync(Guid fakulteId, CancellationToken cancellationToken = default);
    Task<Fakulte?> GetByNameAsync(string fakulteAdi, CancellationToken cancellationToken = default);
    Task<List<Fakulte>> SearchByNameAsync(string aranan, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync( string facultyName, CancellationToken cancellationToken = default);
    Task Update(Fakulte fakulte, CancellationToken cancellationToken = default);
    Task Delete(Fakulte fakulte, CancellationToken cancellationToken = default);
    
}