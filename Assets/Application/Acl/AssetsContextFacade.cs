using eb12258u20241d958.API.Assets.Application.QueryServices;
using eb12258u20241d958.API.Assets.Domain.Model.Queries;
using eb12258u20241d958.API.Assets.Interfaces.Acl;

namespace eb12258u20241d958.API.Assets.Application.Acl;

/// <summary>Implementation of the Assets Anti-Corruption Layer facade.</summary>
/// <remarks>Kevin Lopez</remarks>
public class AssetsContextFacade(IBusQueryService busQueryService) : IAssetsContextFacade
{
    /// <inheritdoc />
    public async Task<int?> FetchTotalSeatsByBusIdAsync(int busId, CancellationToken cancellationToken)
    {
        var bus = await busQueryService.Handle(new GetBusByIdQuery(busId), cancellationToken);
        return bus?.TotalSeats;
    }
}
