using Domain.Entity;
using Domain.Enum;

namespace Domain.Interface;

public interface IUserRepository
{
    void Add (Kullanici kullanici, CancellationToken cancellationToken =  default);
    Task<Kullanici?> GetByEmailAsync(string eposta, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string eposta, CancellationToken cancellationToken = default);
    Task<bool> ExistsByStudentNumberAsync(string ogrenciNumarasi, CancellationToken cancellationToken = default);
    Task<bool> ExistsByRoleAsync(Rol rol, CancellationToken cancellationToken = default);
}
