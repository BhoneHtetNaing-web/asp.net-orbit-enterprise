using ORBIT.Application.DTOs.Tenants;
using ORBIT.Application.Interfaces;
using ORBIT.Domain.Entities;

namespace ORBIT.Application.Services;

public sealed class TenantService : ITenantService
{
    private readonly ITenantRepository _tenantRepository;

    public TenantService(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task<TenantResponse> CreateAsync(
        CreateTenantRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var tenant = Tenant.Create(
            request.Name,
            request.Code);

        var codeExists = await _tenantRepository.ExistsByCodeAsync(
            tenant.Code,
            cancellationToken);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "A tenant with this code already exists.");
        }

        await _tenantRepository.AddAsync(
            tenant,
            cancellationToken);

        await _tenantRepository.SaveChangesAsync(
            cancellationToken);

        return new TenantResponse(
            tenant.Id,
            tenant.Name,
            tenant.Code,
            tenant.Status.ToString(),
            tenant.CreatedAtUtc,
            tenant.UpdatedAtUtc);
    }
}