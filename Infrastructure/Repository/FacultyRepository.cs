using Domain.Entity;
using Domain.Interface;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class FacultyRepository(ApplicationDbContext dbContext) : IFacultyRepository
{
    
    public void Add(Fakulte fakulte, CancellationToken cancellationToken = default)
    {
        dbContext.Fakulteler.Add(fakulte);
    }

    public async Task<List<Fakulte>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Fakulteler.AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <summary>
    /// id ye goreme arama yapildiktan sonra bulamazsa null gelecek diger katmanda yakalamaya bak 
    /// </summary>
    /// <param name="fakulteId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns> fakulte donebilir veya null donebilir </returns>
    public async Task<Fakulte?> GetByIdAsync(Guid fakulteId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Fakulteler.FirstOrDefaultAsync(f => f.Id == fakulteId, cancellationToken);
    }
    
    public async Task<List<Fakulte>> SearchByNameAsync(string? aranan, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Fakulteler.AsNoTracking().Where(f => f.AktifMi);

        if (!string.IsNullOrWhiteSpace(aranan))
        {
            var term = aranan.Trim();
            query = query.Where(f => f.Ad.Contains(term));
        }

        return await query.OrderBy(f => f.Ad).ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="fakulteAdi"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<bool> ExistsByNameAsync(string fakulteAdi, CancellationToken cancellationToken = default)
    {
       return await dbContext.Fakulteler.AnyAsync( f=> f.Ad == fakulteAdi, cancellationToken);
    }

    public Task Update(Fakulte fakulte, CancellationToken cancellationToken = default)
    {
        dbContext.Fakulteler.Update(fakulte);
        return Task.CompletedTask;
    }

    public Task Delete(Fakulte fakulte, CancellationToken cancellationToken = default)
    {
        dbContext.Fakulteler.Remove(fakulte);
        return Task.CompletedTask;
    }
}