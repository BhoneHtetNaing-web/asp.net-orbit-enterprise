using ORBIT.Domain.Entities;

namespace ORBIT.Application.Interfaces;

public interface ITenantRepository
{
    Task<bool> ExistsByCodeAsync(
        string code,
        CancellationToken cancellationToken);

    Task AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}