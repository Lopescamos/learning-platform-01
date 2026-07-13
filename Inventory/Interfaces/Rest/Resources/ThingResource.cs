namespace si730ebu20241d958.API.Inventory.Interfaces.Rest.Resources;

/// <summary>Resource returned for a Thing (audit fields excluded; operationMode as string).</summary>
/// <remarks>Kevin Lopez</remarks>
public record ThingResource(
    int Id,
    string SerialNumber,
    string Model,
    string OperationMode,
    decimal MaximumTemperatureThreshold,
    decimal MinimumHumidityThreshold);
