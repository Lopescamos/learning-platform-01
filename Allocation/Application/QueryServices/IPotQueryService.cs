using LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Allocation.Domain.Model.Queries;

namespace LetPot.Platform.u20241d958.Allocation.Application.QueryServices;

/// <summary>Query service interface for Pot operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IPotQueryService
{
    /// <summary>Handles retrieval of all pots.</summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>All stored pots.</returns>
    Task<IEnumerable<Pot>> Handle(GetAllPotsQuery query, CancellationToken cancellationToken);

    /// <summary>Handles retrieval of a pot by its MAC address.</summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pot if found; otherwise null.</returns>
    Task<Pot?> Handle(GetPotByMacAddressQuery query, CancellationToken cancellationToken);
}
