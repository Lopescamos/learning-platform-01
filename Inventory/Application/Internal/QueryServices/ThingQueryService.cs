using Microsoft.EntityFrameworkCore;
using si730ebu20241d958.API.Inventory.Application.QueryServices;
using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Inventory.Domain.Model.Queries;
using si730ebu20241d958.API.Inventory.Domain.Repositories;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace si730ebu20241d958.API.Inventory.Application.Internal.QueryServices;

/// <summary>Implementation of the Thing query service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class ThingQueryService(IThingRepository thingRepository, AppDbContext context) : IThingQueryService
{
    /// <inheritdoc />
    public async Task<Thing?> Handle(GetThingByIdQuery query, CancellationToken cancellationToken)
        => await context.Set<Thing>().FirstOrDefaultAsync(t => t.Id == query.ThingId, cancellationToken);

    /// <inheritdoc />
    public async Task<Thing?> Handle(GetThingBySerialNumberQuery query, CancellationToken cancellationToken)
        => await thingRepository.FindBySerialNumberAsync(query.SerialNumber, cancellationToken);
}
