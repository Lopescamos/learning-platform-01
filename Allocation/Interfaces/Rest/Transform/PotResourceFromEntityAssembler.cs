using LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Allocation.Interfaces.Rest.Resources;

namespace LetPot.Platform.u20241d958.Allocation.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="Pot"/> entity to a <see cref="PotResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class PotResourceFromEntityAssembler
{
    /// <summary>Maps the entity to a resource.</summary>
    /// <param name="entity">The Pot entity.</param>
    /// <returns>The mapped resource.</returns>
    public static PotResource ToResourceFromEntity(Pot entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "Pot entity cannot be null when converting to resource.");
        return new PotResource(
            entity.Id,
            entity.MacAddress.ToString(),
            entity.CustomerId,
            entity.PreferredHumidityLevel);
    }
}
