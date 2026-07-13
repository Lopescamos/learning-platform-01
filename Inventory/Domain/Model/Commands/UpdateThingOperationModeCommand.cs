using si730ebu20241d958.API.Inventory.Domain.Model.ValueObjects;

namespace si730ebu20241d958.API.Inventory.Domain.Model.Commands;

/// <summary>Command to update the operation mode of an existing Thing.</summary>
/// <remarks>Kevin Lopez</remarks>
public record UpdateThingOperationModeCommand(Guid SerialNumber, EOperationMode OperationMode);
