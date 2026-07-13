using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Inventory.Domain.Model.Commands;
using si730ebu20241d958.API.Shared.Application.Model;

namespace si730ebu20241d958.API.Inventory.Application.CommandServices;

/// <summary>Command service interface for Thing operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IThingCommandService
{
    /// <summary>Handles the creation of a new Thing.</summary>
    Task<Result<Thing>> Handle(CreateThingCommand command, CancellationToken cancellationToken);

    /// <summary>Handles the update of a Thing operation mode.</summary>
    Task<Result<Thing>> Handle(UpdateThingOperationModeCommand command, CancellationToken cancellationToken);
}
