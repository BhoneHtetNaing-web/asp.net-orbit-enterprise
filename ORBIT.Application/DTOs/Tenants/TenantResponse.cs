namespace ORBIT.Application.DTOs.Tenants;

public sealed record TenantResponse(
    Guid Id,
    string Name,
    string Code,
    string Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc
);