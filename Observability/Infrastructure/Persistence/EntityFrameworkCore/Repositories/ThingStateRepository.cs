using Microsoft.EntityFrameworkCore;
using si730ebu20241d958.API.Observability.Domain.Model.Aggregates;
using si730ebu20241d958.API.Observability.Domain.Repositories;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace si730ebu20241d958.API.Observability.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the ThingState aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public class ThingStateRepository(AppDbContext context)
    : BaseRepository<ThingState>(context), IThingStateRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByThingSerialNumberAndCollectedAtAsync(
        Guid thingSerialNumber, DateTime collectedAt, CancellationToken cancellationToken)
        => await Context.Set<ThingState>()
            .AnyAsync(s => s.ThingSerialNumber.Value == thingSerialNumber
                        && s.CollectedAt == collectedAt, cancellationToken);
}
