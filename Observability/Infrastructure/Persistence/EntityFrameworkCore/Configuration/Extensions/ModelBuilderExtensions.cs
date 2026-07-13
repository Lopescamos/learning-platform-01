using Microsoft.EntityFrameworkCore;
using si730ebu20241d958.API.Observability.Domain.Model.Aggregates;

namespace si730ebu20241d958.API.Observability.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Observability bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the Observability bounded context entity configuration.</summary>
    /// <param name="builder">The model builder instance.</param>
    public static void ApplyObservabilityConfiguration(this ModelBuilder builder)
    {
        builder.Entity<ThingState>().HasKey(t => t.Id);
        builder.Entity<ThingState>().Property(t => t.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<ThingState>().Property(t => t.CurrentOperationMode).IsRequired();
        builder.Entity<ThingState>().Property(t => t.CurrentTemperature).IsRequired();
        builder.Entity<ThingState>().Property(t => t.CurrentHumidity).IsRequired();
        builder.Entity<ThingState>().Property(t => t.CollectedAt).IsRequired();

        builder.Entity<ThingState>().OwnsOne(i => i.ThingSerialNumber, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(c => c.Value).IsRequired().HasColumnName("ThingSerialNumber");
        });
    }
}
