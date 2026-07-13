using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Inventory.Domain.Model.Queries;

namespace si730ebu20241d958.API.Inventory.Application.QueryServices;

/// <summary>Query service interface for Thing operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IThingQueryService
{
    /// <summary>Handles retrieval of a Thing by id.</summary>
    Task<Thing?> Handle(GetThingByIdQuery query, CancellationToken cancellationToken);

    /// <summary>Handles retrieval of a Thing by serial number.</summary>
    Task<Thing?> Handle(GetThingBySerialNumberQuery query, CancellationToken cancellationToken);
}
