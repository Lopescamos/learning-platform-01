using si730ebu20241d958.API.Observability.Domain.Model.Aggregates;
using si730ebu20241d958.API.Shared.Domain.Repositories;

namespace si730ebu20241d958.API.Observability.Domain.Repositories;

/// <summary>Repository interface for the ThingState aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IThingStateRepository : IBaseRepository<ThingState>
{
    /// <summary>Checks if a ThingState with the given serial number and collectedAt already exists.</summary>
    Task<bool> ExistsByThingSerialNumberAndCollectedAtAsync(
        Guid thingSerialNumber, DateTime collectedAt, CancellationToken cancellationToken);
}
