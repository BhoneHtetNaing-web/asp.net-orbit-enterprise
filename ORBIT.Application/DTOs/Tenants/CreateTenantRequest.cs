namespace ORBIT.Application.DTOs.Tenants;

public sealed record CreateTenantRequest(
    string Name,
    string Code
);