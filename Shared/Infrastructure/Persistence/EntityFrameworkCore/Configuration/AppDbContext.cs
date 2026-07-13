using Microsoft.EntityFrameworkCore;
using si730ebu20241d958.API.Inventory.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using si730ebu20241d958.API.Observability.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Application database context for the IRRIOT API.</summary>
/// <remarks>Kevin Lopez</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyInventoryConfiguration();
        builder.ApplyObservabilityConfiguration();

        builder.UseSnakeCaseNamingConvention();
    }
}
