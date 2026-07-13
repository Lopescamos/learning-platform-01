using si730ebu20241d958.API.Inventory.Application.CommandServices;
using si730ebu20241d958.API.Inventory.Application.QueryServices;
using si730ebu20241d958.API.Inventory.Domain.Model.Commands;
using si730ebu20241d958.API.Inventory.Domain.Model.Queries;
using si730ebu20241d958.API.Inventory.Domain.Model.ValueObjects;
using si730ebu20241d958.API.Inventory.Interfaces.Acl;

namespace si730ebu20241d958.API.Inventory.Application.Acl;

/// <summary>Implementation of the Inventory Anti-Corruption Layer facade.</summary>
/// <remarks>Kevin Lopez</remarks>
public class InventoryContextFacade(
    IThingQueryService thingQueryService,
    IThingCommandService thingCommandService) : IInventoryContextFacade
{
    /// <inheritdoc />
    public async Task<bool> ExistsThingBySerialNumber(Guid serialNumber, CancellationToken cancellationToken)
    {
        var thing = await thingQueryService.Handle(new GetThingBySerialNumberQuery(serialNumber), cancellationToken);
        return thing is not null;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateThingOperationMode(Guid serialNumber, EOperationMode operationMode, CancellationToken cancellationToken)
    {
        var result = await thingCommandService.Handle(
            new UpdateThingOperationModeCommand(serialNumber, operationMode),
            cancellationToken);
        return result.IsSuccess;
    }
}
