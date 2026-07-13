using Microsoft.EntityFrameworkCore;
using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;

namespace si730ebu20241d958.API.Inventory.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Inventory bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the Inventory bounded context entity configuration.</summary>
    /// <param name="builder">The model builder instance.</param>
    public static void ApplyInventoryConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Thing>().HasKey(t => t.Id);
        builder.Entity<Thing>().Property(t => t.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Thing>().Property(t => t.Model).IsRequired();
        builder.Entity<Thing>().Property(t => t.OperationMode).IsRequired();
        builder.Entity<Thing>().Property(t => t.MaximumTemperatureThreshold).IsRequired();
        builder.Entity<Thing>().Property(t => t.MinimumHumidityThreshold).IsRequired();

        builder.Entity<Thing>().OwnsOne(i => i.SerialNumber, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(c => c.Value).IsRequired().HasColumnName("SerialNumber");
        });
    }
}
