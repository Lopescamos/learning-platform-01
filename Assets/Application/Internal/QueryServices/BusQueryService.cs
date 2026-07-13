using eb12258u20241d958.API.Assets.Application.QueryServices;
using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Assets.Domain.Model.Queries;
using eb12258u20241d958.API.Assets.Domain.Repositories;

namespace eb12258u20241d958.API.Assets.Application.Internal.QueryServices;

/// <summary>Implementation of the Bus query service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class BusQueryService(IBusRepository busRepository) : IBusQueryService
{
    /// <inheritdoc />
    public async Task<Bus?> Handle(GetBusByIdQuery query, CancellationToken cancellationToken)
        => await busRepository.FindByIdAsync(query.BusId, cancellationToken);
}
