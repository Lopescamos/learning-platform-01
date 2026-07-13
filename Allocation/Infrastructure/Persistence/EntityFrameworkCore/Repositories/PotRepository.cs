using LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Allocation.Domain.Repositories;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LetPot.Platform.u20241d958.Allocation.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the Pot aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public class PotRepository(AppDbContext context) : BaseRepository<Pot>(context), IPotRepository
{
    /// <inheritdoc />
    public async Task<Pot?> FindByMacAddressAsync(string macAddress, CancellationToken cancellationToken)
        => await Context.Set<Pot>()
            .FirstOrDefaultAsync(p => p.MacAddress.Address == macAddress, cancellationToken);
}
