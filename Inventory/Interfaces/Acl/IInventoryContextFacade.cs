using si730ebu20241d958.API.Inventory.Domain.Model.ValueObjects;

namespace si730ebu20241d958.API.Inventory.Interfaces.Acl;

/// <summary>Anti-Corruption Layer facade exposing Inventory capabilities to other bounded contexts.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IInventoryContextFacade
{
    /// <summary>Checks whether a Thing with the given serial number exists in Inventory.</summary>
    Task<bool> ExistsThingBySerialNumber(Guid serialNumber, CancellationToken cancellationToken);

    /// <summary>Updates the operation mode of the referenced Thing.</summary>
    Task<bool> UpdateThingOperationMode(Guid serialNumber, EOperationMode operationMode, CancellationToken cancellationToken);
}
