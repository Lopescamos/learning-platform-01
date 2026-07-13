namespace si730ebu20241d958.API.Observability.Interfaces.Rest.Resources;

/// <summary>Resource returned for a ThingState (audit fields excluded).</summary>
/// <remarks>Kevin Lopez</remarks>
public record ThingStateResource(
    int Id,
    string ThingSerialNumber,
    int CurrentOperationMode,
    decimal CurrentTemperature,
    decimal CurrentHumidity,
    DateTime CollectedAt);
