using Domain.Entity;
using Domain.Interface;
using Infrastructure.Persistence;

namespace Infrastructure.Repository;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    public async Task AddAsync(Kullanici kullanici, CancellationToken cancellationToken = default)
    {
        await _dbContext.Kullanicilar.AddAsync(kullanici, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}