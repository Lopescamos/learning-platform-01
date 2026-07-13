using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Assets.Domain.Model.Queries;

namespace eb12258u20241d958.API.Assets.Application.QueryServices;

/// <summary>Query service interface for Bus operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IBusQueryService
{
    /// <summary>Handles retrieval of a bus by its identifier.</summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The bus if found; otherwise null.</returns>
    Task<Bus?> Handle(GetBusByIdQuery query, CancellationToken cancellationToken);
}
