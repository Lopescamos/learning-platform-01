using LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace LetPot.Platform.u20241d958.Allocation.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Allocation bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the Allocation bounded context entity configuration.</summary>
    /// <param name="builder">The model builder instance.</param>
    public static void ApplyAllocationConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Pot>().HasKey(p => p.Id);
        builder.Entity<Pot>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Pot>().Property(p => p.CustomerId).IsRequired();
        builder.Entity<Pot>().Property(p => p.PreferredHumidityLevel).IsRequired();

        builder.Entity<Pot>().OwnsOne(i => i.MacAddress, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(c => c.Address).IsRequired().HasColumnName("MacAddress");
        });
    }
}
