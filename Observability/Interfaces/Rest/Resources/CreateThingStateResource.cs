namespace si730ebu20241d958.API.Observability.Interfaces.Rest.Resources;

/// <summary>Resource for creating a new ThingState.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateThingStateResource(
    Guid ThingSerialNumber,
    int CurrentOperationMode,
    decimal CurrentTemperature,
    decimal CurrentHumidity,
    DateTime CollectedAt);
