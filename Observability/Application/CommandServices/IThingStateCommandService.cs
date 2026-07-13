using si730ebu20241d958.API.Observability.Domain.Model.Aggregates;
using si730ebu20241d958.API.Observability.Domain.Model.Commands;
using si730ebu20241d958.API.Shared.Application.Model;

namespace si730ebu20241d958.API.Observability.Application.CommandServices;

/// <summary>Command service interface for ThingState operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IThingStateCommandService
{
    /// <summary>Handles the creation of a new ThingState.</summary>
    Task<Result<ThingState>> Handle(CreateThingStateCommand command, CancellationToken cancellationToken);
}
