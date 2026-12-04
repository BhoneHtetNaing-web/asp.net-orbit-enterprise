using ORBIT.Application.DTOs.Tenants;

namespace ORBIT.Application.Interfaces;

public interface ITenantService
{
    Task<TenantResponse> CreateAsync(
        CreateTenantRequest request,
        CancellationToken cancellationToken);
}