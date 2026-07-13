using LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Shared.Domain.Repositories;

namespace LetPot.Platform.u20241d958.Allocation.Domain.Repositories;

/// <summary>Repository interface for the Pot aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IPotRepository : IBaseRepository<Pot>
{
    /// <summary>Finds a pot by its MAC address.</summary>
    /// <param name="macAddress">The MAC address value.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pot if found; otherwise null.</returns>
    Task<Pot?> FindByMacAddressAsync(string macAddress, CancellationToken cancellationToken);
}
