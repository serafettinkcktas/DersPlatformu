using Domain.Entity;
using Domain.Interface;
using Infrastructure.Persistence;

namespace Infrastructure.Repository;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{

    public async Task AddAsync(Kullanici kullanici, CancellationToken cancellationToken = default)
    {
        await dbContext.Kullanicilar.AddAsync(kullanici, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
