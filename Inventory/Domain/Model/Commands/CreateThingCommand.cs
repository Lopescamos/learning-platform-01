namespace si730ebu20241d958.API.Inventory.Domain.Model.Commands;

/// <summary>Command to create a new Thing.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateThingCommand(
    string Model,
    decimal MaximumTemperatureThreshold,
    decimal MinimumHumidityThreshold);
