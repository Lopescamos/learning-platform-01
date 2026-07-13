using eb12258u20241d958.API.Operations.Domain.Model.Aggregates;
using eb12258u20241d958.API.Operations.Domain.Model.Commands;
using eb12258u20241d958.API.Shared.Application.Model;

namespace eb12258u20241d958.API.Operations.Application.CommandServices;

/// <summary>Command service interface for Assignment operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IAssignmentCommandService
{
    /// <summary>Handles the creation of a new assignment.</summary>
    /// <param name="command">The create assignment command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the created Assignment or an error.</returns>
    Task<Result<Assignment>> Handle(CreateAssignmentCommand command, CancellationToken cancellationToken);
}
