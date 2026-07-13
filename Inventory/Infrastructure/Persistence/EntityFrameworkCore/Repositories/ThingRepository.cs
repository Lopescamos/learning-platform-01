using Microsoft.EntityFrameworkCore;
using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Inventory.Domain.Repositories;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace si730ebu20241d958.API.Inventory.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the Thing aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public class ThingRepository(AppDbContext context) : BaseRepository<Thing>(context), IThingRepository
{
    /// <inheritdoc />
    public async Task<Thing?> FindBySerialNumberAsync(Guid serialNumber, CancellationToken cancellationToken)
        => await Context.Set<Thing>()
            .FirstOrDefaultAsync(t => t.SerialNumber.Value == serialNumber, cancellationToken);
}
