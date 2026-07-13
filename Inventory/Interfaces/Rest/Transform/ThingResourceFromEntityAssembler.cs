using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Inventory.Interfaces.Rest.Resources;

namespace si730ebu20241d958.API.Inventory.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="Thing"/> entity to a <see cref="ThingResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ThingResourceFromEntityAssembler
{
    /// <summary>Maps the entity to a resource.</summary>
    public static ThingResource ToResourceFromEntity(Thing entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "Thing entity cannot be null when converting to resource.");
        return new ThingResource(
            entity.Id,
            entity.SerialNumber.ToString(),
            entity.Model,
            entity.OperationMode.ToString(),
            entity.MaximumTemperatureThreshold,
            entity.MinimumHumidityThreshold);
    }
}
