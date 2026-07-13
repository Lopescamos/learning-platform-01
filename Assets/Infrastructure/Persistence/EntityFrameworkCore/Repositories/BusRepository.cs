using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Assets.Domain.Repositories;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace eb12258u20241d958.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the Bus aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public class BusRepository(AppDbContext context) : BaseRepository<Bus>(context), IBusRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByVehiclePlateAsync(string vehiclePlate, CancellationToken cancellationToken)
        => await Context.Set<Bus>()
            .AnyAsync(b => b.VehiclePlate.Value == vehiclePlate, cancellationToken);
}
