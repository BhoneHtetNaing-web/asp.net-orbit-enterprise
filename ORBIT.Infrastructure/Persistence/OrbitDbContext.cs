using Microsoft.EntityFrameworkCore;
using ORBIT.Domain.Entities;
using ORBIT.Infrastructure.Persistence.Configurations;

namespace ORBIT.Infrastructure.Persistence;

public sealed class OrbitDbContext : DbContext
{
    public OrbitDbContext(
        DbContextOptions<OrbitDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("public");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OrbitDbContext).Assembly);
    }
}