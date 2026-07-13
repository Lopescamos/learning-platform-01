using si730ebu20241d958.API.Inventory.Domain.Model.Commands;
using si730ebu20241d958.API.Inventory.Interfaces.Rest.Resources;

namespace si730ebu20241d958.API.Inventory.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="CreateThingResource"/> into a <see cref="CreateThingCommand"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreateThingCommandFromResourceAssembler
{
    /// <summary>Maps the resource to a command.</summary>
    public static CreateThingCommand ToCommandFromResource(CreateThingResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));
        return new CreateThingCommand(
            resource.Model,
            resource.MaximumTemperatureThreshold,
            resource.MinimumHumidityThreshold);
    }
}
