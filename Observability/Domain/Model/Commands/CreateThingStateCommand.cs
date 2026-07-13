namespace si730ebu20241d958.API.Observability.Domain.Model.Commands;

/// <summary>Command to create a new ThingState.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateThingStateCommand(
    Guid ThingSerialNumber,
    int CurrentOperationMode,
    decimal CurrentTemperature,
    decimal CurrentHumidity,
    DateTime CollectedAt);
