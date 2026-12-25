using Domain.Entity;
using Domain.Enum;
using Domain.Interface;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public void Add(Kullanici kullanici, CancellationToken cancellationToken = default)
    {
        dbContext.Kullanicilar.Add(kullanici);
    }

    public async Task<Kullanici?> GetByEmailAsync(string eposta, CancellationToken cancellationToken = default)
    {
        return await dbContext.Kullanicilar
            .AsNoTracking()
            .Include(k => k.Bolum)
            .FirstOrDefaultAsync(k => k.Eposta == eposta, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string eposta, CancellationToken cancellationToken = default)
    {
        return await dbContext.Kullanicilar.AnyAsync(k => k.Eposta == eposta, cancellationToken);
    }

    public async Task<bool> ExistsByStudentNumberAsync(string ogrenciNumarasi, CancellationToken cancellationToken = default)
    {
        return await dbContext.Kullanicilar.AnyAsync(k => k.OgrenciNumarasi == ogrenciNumarasi, cancellationToken);
    }

    public async Task<bool> ExistsByRoleAsync(Rol rol, CancellationToken cancellationToken = default)
    {
        return await dbContext.Kullanicilar.AnyAsync(k => k.Rol == rol, cancellationToken);
    }
}
