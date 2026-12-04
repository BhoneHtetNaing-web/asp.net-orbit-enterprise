using ORBIT.Domain.Enums;

namespace ORBIT.Domain.Entities;

public sealed class Tenant
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public TenantStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    // Required by Entity Framework Core
    private Tenant()
    {
    }

    private Tenant(string name, string code)
    {
        Id = Guid.NewGuid();

        Name = NormalizeName(name);
        Code = NormalizeCode(code);

        Status = TenantStatus.Active;

        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public static Tenant Create(string name, string code)
    {
        return new Tenant(name, code);
    }

    public void UpdateName(string name)
    {
        Name = NormalizeName(name);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Activate()
    {
        Status = TenantStatus.Active;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Suspend()
    {
        Status = TenantStatus.Suspended;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Tenant name is required.",
                nameof(name));
        }

        name = name.Trim();

        if (name.Length > 200)
        {
            throw new ArgumentException(
                "Tenant name cannot exceed 200 characters.",
                nameof(name));
        }

        return name;
    }

    private static string NormalizeCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException(
                "Tenant code is required.",
                nameof(code));
        }

        code = code.Trim().ToUpperInvariant();

        if (code.Length is < 3 or > 32)
        {
            throw new ArgumentException(
                "Tenant code must contain 3 to 32 characters.",
                nameof(code));
        }

        foreach (char character in code)
        {
            if (!char.IsAsciiLetterOrDigit(character) &&
                character != '-')
            {
                throw new ArgumentException(
                    "Tenant code may only contain letters, numbers and hyphens.",
                    nameof(code));
            }
        }

        return code;
    }
}