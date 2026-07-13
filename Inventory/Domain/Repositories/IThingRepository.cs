using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Shared.Domain.Repositories;

namespace si730ebu20241d958.API.Inventory.Domain.Repositories;

/// <summary>Repository interface for the Thing aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IThingRepository : IBaseRepository<Thing>
{
    /// <summary>Finds a thing by its serial number.</summary>
    Task<Thing?> FindBySerialNumberAsync(Guid serialNumber, CancellationToken cancellationToken);
}
