using LetPot.Platform.u20241d958.Allocation.Application.QueryServices;
using LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Allocation.Domain.Model.Queries;
using LetPot.Platform.u20241d958.Allocation.Domain.Repositories;

namespace LetPot.Platform.u20241d958.Allocation.Application.Internal.QueryServices;

/// <summary>Implementation of the Pot query service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class PotQueryService(IPotRepository potRepository) : IPotQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<Pot>> Handle(GetAllPotsQuery query, CancellationToken cancellationToken)
        => await potRepository.ListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Pot?> Handle(GetPotByMacAddressQuery query, CancellationToken cancellationToken)
        => await potRepository.FindByMacAddressAsync(query.MacAddress, cancellationToken);
}
