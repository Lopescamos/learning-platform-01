using System.Globalization;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Resources;

namespace LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="DataRecord"/> entity to a <see cref="DataRecordResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class DataRecordResourceFromEntityAssembler
{
    private const string EmittedAtFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>Maps the entity to a resource.</summary>
    /// <param name="entity">The DataRecord entity.</param>
    /// <returns>The mapped resource.</returns>
    public static DataRecordResource ToResourceFromEntity(DataRecord entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "DataRecord entity cannot be null when converting to resource.");
        return new DataRecordResource(
            entity.Id,
            entity.MacAddress.Address,
            entity.OperationMode.ToString(),
            entity.TargetHumidityLevel.Value,
            entity.CurrentHumidityLevel.Value,
            entity.OperationPhase.ToString(),
            entity.EmittedAt.ToString(EmittedAtFormat, CultureInfo.InvariantCulture));
    }
}
