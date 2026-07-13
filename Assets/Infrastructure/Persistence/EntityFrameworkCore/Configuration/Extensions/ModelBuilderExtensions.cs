using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace eb12258u20241d958.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Assets bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the Assets bounded context entity configuration.</summary>
    /// <param name="builder">The model builder instance.</param>
    public static void ApplyAssetsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Bus>().HasKey(b => b.Id);
        builder.Entity<Bus>().Property(b => b.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Bus>().Property(b => b.FuelTankType).IsRequired().HasConversion<string>();
        builder.Entity<Bus>().Property(b => b.DistrictId).IsRequired();
        builder.Entity<Bus>().Property(b => b.TotalSeats).IsRequired();

        builder.Entity<Bus>().OwnsOne(b => b.VehiclePlate, vp =>
        {
            vp.WithOwner().HasForeignKey("Id");
            vp.Property(p => p.Value).IsRequired().HasColumnName("VehiclePlate");
        });
    }
}
