namespace si730ebu20241d958.API.Inventory.Domain.Model;

/// <summary>Error codes for the Inventory bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum InventoryError
{
    None,
    ThingNotFound,
    DuplicateSerialNumber,
    InvalidMaximumTemperatureThreshold,
    InvalidMinimumHumidityThreshold,
    InvalidModel,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
