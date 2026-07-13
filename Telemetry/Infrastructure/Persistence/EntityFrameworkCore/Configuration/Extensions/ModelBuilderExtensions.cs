using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace LetPot.Platform.u20241d958.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Telemetry bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the Telemetry bounded context entity configuration.</summary>
    /// <param name="builder">The model builder instance.</param>
    public static void ApplyTelemetryConfiguration(this ModelBuilder builder)
    {
        builder.Entity<DataRecord>().HasKey(c => c.Id);
        builder.Entity<DataRecord>().Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<DataRecord>().Property(c => c.OperationMode).IsRequired();
        builder.Entity<DataRecord>().Property(c => c.OperationPhase).IsRequired();
        builder.Entity<DataRecord>().Property(c => c.EmittedAt).IsRequired();

        builder.Entity<DataRecord>().OwnsOne(i => i.MacAddress, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(c => c.Address).IsRequired().HasColumnName("MacAddress");
        });

        builder.Entity<DataRecord>().OwnsOne(i => i.TargetHumidityLevel, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(c => c.Value).IsRequired().HasColumnName("TargetHumidityLevel");
        });

        builder.Entity<DataRecord>().OwnsOne(i => i.CurrentHumidityLevel, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(c => c.Value).IsRequired().HasColumnName("CurrentHumidityLevel");
        });
    }
}
