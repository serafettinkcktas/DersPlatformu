using Domain.Entity;
using Domain.Interface;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class DepartmentRepository(ApplicationDbContext context) : IDepartmentRepository
{
    // TODO : task ile completed olarak donunce uow otomatik kaydederse tamamdr 
    public void Add(Bolum bolum, CancellationToken cancellationToken = default)
    {
        context.Bolumler.Add(bolum);
    }

    public async Task<List<Bolum>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Bolumler.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Bolum?> GetByIdAsync(Guid bolumId, CancellationToken cancellationToken = default)
    {
        return await context.Bolumler.FirstOrDefaultAsync(f => f.Id == bolumId, cancellationToken);
    }

    public async Task<List<Bolum>> SearchByNameAsync(string? aranan, CancellationToken cancellationToken = default)
    {
        var query = context.Bolumler.AsNoTracking().Where(f => f.AktifMi);

        if (!string.IsNullOrWhiteSpace(aranan))
        {
            var term = aranan.Trim();
            query = query.Where(f => f.Ad.Contains(term));
        }

        return await query.OrderBy(f => f.Ad).ToListAsync(cancellationToken);
    }
    
    public async Task<Bolum?> ExistsByNameAsync(Guid fakulteId,string bolumAdi, CancellationToken cancellationToken = default)
    {
      return await context.Bolumler
          .AsNoTracking()
          .FirstOrDefaultAsync(f => f.Ad == bolumAdi 
                                    && f.AktifMi 
                                    && f.FakulteId == fakulteId,
              cancellationToken);
    }

    public Task Update(Bolum bolum, CancellationToken cancellationToken = default)
    {
        context.Bolumler.Update(bolum);
        return Task.CompletedTask;
    }

    public Task Delete(Bolum bolum, CancellationToken cancellationToken = default)
    {
        context.Bolumler.Remove(bolum);
        return Task.CompletedTask;
    }

    public async Task<List<Bolum>> GetDepartmentsByFacultyIdAsync(Guid facultyId, CancellationToken cancellationToken = default)
    {
        return  await context.Bolumler
            .AsNoTracking()
            .Where(b=> b.FakulteId == facultyId)
            .ToListAsync(cancellationToken);
    }
}