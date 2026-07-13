using si730ebu20241d958.API.Observability.Domain.Model.Commands;
using si730ebu20241d958.API.Observability.Interfaces.Rest.Resources;

namespace si730ebu20241d958.API.Observability.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="CreateThingStateResource"/> into a <see cref="CreateThingStateCommand"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreateThingStateCommandFromResourceAssembler
{
    /// <summary>Maps the resource to a command.</summary>
    public static CreateThingStateCommand ToCommandFromResource(CreateThingStateResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));
        return new CreateThingStateCommand(
            resource.ThingSerialNumber,
            resource.CurrentOperationMode,
            resource.CurrentTemperature,
            resource.CurrentHumidity,
            resource.CollectedAt);
    }
}
