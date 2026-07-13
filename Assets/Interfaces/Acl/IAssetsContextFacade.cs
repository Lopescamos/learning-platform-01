namespace eb12258u20241d958.API.Assets.Interfaces.Acl;

/// <summary>Anti-Corruption Layer facade exposing Assets capabilities to other bounded contexts.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IAssetsContextFacade
{
    /// <summary>Fetches the total seats of a bus by its identifier.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The total seats of the bus, or null if the bus does not exist.</returns>
    Task<int?> FetchTotalSeatsByBusIdAsync(int busId, CancellationToken cancellationToken);
}
