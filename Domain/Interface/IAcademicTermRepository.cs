using Domain.Entity;

namespace Domain.Interface;

public interface IAcademicTermRepository
{
    void Create (AkademikDonem akademikDonem, CancellationToken cancellationToken = default);
    Task<List<AkademikDonem>>GetAllAsync(CancellationToken cancellationToken = default);
    Task<AkademikDonem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AkademikDonem?> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<List<AkademikDonem>> SearchByNameAsync(string? aranan, CancellationToken cancellationToken = default);
    Task Update(AkademikDonem akademikDonem, CancellationToken cancellationToken = default);
}