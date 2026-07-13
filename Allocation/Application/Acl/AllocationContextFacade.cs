using LetPot.Platform.u20241d958.Allocation.Application.QueryServices;
using LetPot.Platform.u20241d958.Allocation.Domain.Model.Queries;
using LetPot.Platform.u20241d958.Allocation.Interfaces.Acl;

namespace LetPot.Platform.u20241d958.Allocation.Application.Acl;

/// <summary>Implementation of the Allocation Anti-Corruption Layer facade.</summary>
/// <remarks>Kevin Lopez</remarks>
public class AllocationContextFacade(IPotQueryService potQueryService) : IAllocationContextFacade
{
    /// <inheritdoc />
    public async Task<bool> ExistsPotByMacAddress(string macAddress, CancellationToken cancellationToken)
    {
        var query = new GetPotByMacAddressQuery(macAddress);
        var pot = await potQueryService.Handle(query, cancellationToken);
        return pot is not null;
    }
}
