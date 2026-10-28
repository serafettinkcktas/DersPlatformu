using Domain.Entity;

namespace Domain.Interface;

public interface IUserRepository
{
    Task AddAsync (Kullanici kullanici, CancellationToken cancellationToken =  default);
    
}