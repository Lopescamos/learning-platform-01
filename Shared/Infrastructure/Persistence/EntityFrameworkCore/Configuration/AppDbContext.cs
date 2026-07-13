using eb12258u20241d958.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using eb12258u20241d958.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Application database context for the FIRSTstudent platform.</summary>
/// <param name="options">The options for the database context.</param>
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

        // Assets Context
        builder.ApplyAssetsConfiguration();

        // Operations Context
        builder.ApplyOperationsConfiguration();

        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}
