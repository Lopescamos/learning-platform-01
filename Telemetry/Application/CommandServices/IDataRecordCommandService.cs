using LetPot.Platform.u20241d958.Shared.Application.Model;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Commands;

namespace LetPot.Platform.u20241d958.Telemetry.Application.CommandServices;

/// <summary>Command service interface for DataRecord operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IDataRecordCommandService
{
    /// <summary>Handles the creation of a new data record.</summary>
    /// <param name="command">The create data record command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the created DataRecord or an error.</returns>
    Task<Result<DataRecord>> Handle(CreateDataRecordCommand command, CancellationToken cancellationToken);
}
