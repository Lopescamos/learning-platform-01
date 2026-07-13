using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Assets.Domain.Model.Commands;
using eb12258u20241d958.API.Shared.Application.Model;

namespace eb12258u20241d958.API.Assets.Application.CommandServices;

/// <summary>Command service interface for Bus operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IBusCommandService
{
    /// <summary>Handles the creation of a new bus.</summary>
    /// <param name="command">The create bus command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the created Bus or an error.</returns>
    Task<Result<Bus>> Handle(CreateBusCommand command, CancellationToken cancellationToken);
}
