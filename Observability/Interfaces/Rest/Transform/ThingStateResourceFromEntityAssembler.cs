using si730ebu20241d958.API.Observability.Domain.Model.Aggregates;
using si730ebu20241d958.API.Observability.Interfaces.Rest.Resources;

namespace si730ebu20241d958.API.Observability.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="ThingState"/> entity to a <see cref="ThingStateResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ThingStateResourceFromEntityAssembler
{
    /// <summary>Maps the entity to a resource.</summary>
    public static ThingStateResource ToResourceFromEntity(ThingState entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "ThingState entity cannot be null when converting to resource.");
        return new ThingStateResource(
            entity.Id,
            entity.ThingSerialNumber.ToString(),
            entity.CurrentOperationMode,
            entity.CurrentTemperature,
            entity.CurrentHumidity,
            entity.CollectedAt);
    }
}
