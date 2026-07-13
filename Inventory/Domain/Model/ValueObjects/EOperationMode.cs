namespace si730ebu20241d958.API.Inventory.Domain.Model.ValueObjects;

/// <summary>Operation modes supported by an IoT device.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum EOperationMode
{
    ScheduleDriven = 0,
    TemperatureDriven = 1,
    HumidityDriven = 2
}
