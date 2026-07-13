using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Assets.Interfaces.Rest.Resources;

namespace eb12258u20241d958.API.Assets.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="Bus"/> entity to a <see cref="BusResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class BusResourceFromEntityAssembler
{
    /// <summary>Maps the entity to a resource.</summary>
    /// <param name="entity">The Bus entity.</param>
    /// <returns>The mapped resource.</returns>
    public static BusResource ToResourceFromEntity(Bus entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "Bus entity cannot be null when converting to resource.");
        return new BusResource(
            entity.Id,
            entity.VehiclePlate.ToString(),
            entity.FuelTankType.ToString(),
            entity.DistrictId,
            entity.TotalSeats);
    }
}
