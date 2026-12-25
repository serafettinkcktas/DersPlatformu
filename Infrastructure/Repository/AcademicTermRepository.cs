using Domain.Entity;
using Domain.Enum;
using Domain.Interface;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class AcademicTermRepository(ApplicationDbContext context) : IAcademicTermRepository
{
    public void Create(AkademikDonem akademikDonem, CancellationToken cancellationToken = default)
    {
        context.AkademikDonemler.Add(akademikDonem);
    }

    public async Task<List<AkademikDonem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.AkademikDonemler
            .AsNoTracking()
            .Where(d => d.AktifMi)
            .OrderByDescending(d => d.BaslangicTarihi)
            .ToListAsync(cancellationToken);
    }

    public async Task<AkademikDonem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.AkademikDonemler
            .FirstOrDefaultAsync(a => a.Id == id && a.AktifMi, cancellationToken);
    }

    public async Task<AkademikDonem?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await context.AkademikDonemler
            .FirstOrDefaultAsync(d => d.AktifMi && d.Durum == DonemDurumu.AKTIF, cancellationToken);
    }

    public async Task<List<AkademikDonem>> SearchByNameAsync(string? aranan, CancellationToken cancellationToken = default)
    {
        if (aranan == null)
            return await context.AkademikDonemler.ToListAsync(cancellationToken);
        
        return await  context.AkademikDonemler
            .Where(d=> d.Ad.Contains(aranan))
            .ToListAsync(cancellationToken);
    }

    public Task Update(AkademikDonem akademikDonem, CancellationToken cancellationToken = default)
    {
        context.AkademikDonemler.Update(akademikDonem);
        return Task.CompletedTask;
    }
}