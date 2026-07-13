using LetPot.Platform.u20241d958.Allocation.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using LetPot.Platform.u20241d958.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Microsoft.EntityFrameworkCore;

namespace LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Application database context for the LetPot Operation Data System.</summary>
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

        // Telemetry Context
        builder.ApplyTelemetryConfiguration();

        // Allocation Context
        builder.ApplyAllocationConfiguration();

        // General snake_case naming convention
        builder.UseSnakeCaseNamingConvention();
    }
}
