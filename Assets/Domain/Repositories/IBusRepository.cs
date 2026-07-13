using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Shared.Domain.Repositories;

namespace eb12258u20241d958.API.Assets.Domain.Repositories;

/// <summary>Repository contract for the Bus aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IBusRepository : IBaseRepository<Bus>
{
    /// <summary>Determines whether a bus with the given vehicle plate already exists.</summary>
    /// <param name="vehiclePlate">The vehicle plate to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a bus with that plate exists.</returns>
    Task<bool> ExistsByVehiclePlateAsync(string vehiclePlate, CancellationToken cancellationToken);
}
