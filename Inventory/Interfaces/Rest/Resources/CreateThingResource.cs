namespace si730ebu20241d958.API.Inventory.Interfaces.Rest.Resources;

/// <summary>Resource for creating a new Thing.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateThingResource(
    string Model,
    decimal MaximumTemperatureThreshold,
    decimal MinimumHumidityThreshold);
