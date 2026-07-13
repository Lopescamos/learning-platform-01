using eb12258u20241d958.API.Assets.Domain.Model.Commands;
using eb12258u20241d958.API.Assets.Domain.Model.ValueObjects;
using eb12258u20241d958.API.Assets.Interfaces.Rest.Resources;

namespace eb12258u20241d958.API.Assets.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="CreateBusResource"/> into a <see cref="CreateBusCommand"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreateBusCommandFromResourceAssembler
{
    /// <summary>Maps the resource to a command, parsing the fuel tank type.</summary>
    /// <param name="resource">The incoming resource.</param>
    /// <returns>The mapped command.</returns>
    /// <exception cref="ArgumentException">Thrown when the fuel tank type is invalid.</exception>
    public static CreateBusCommand ToCommandFromResource(CreateBusResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));

        if (!Enum.TryParse<EFuelTankType>(resource.FuelTankType, true, out var fuelTankType))
            throw new ArgumentException(
                $"Invalid fuel tank type: '{resource.FuelTankType}'. Valid values are A, B, C or D.");

        return new CreateBusCommand(
            resource.VehiclePlate,
            fuelTankType,
            resource.DistrictId,
            resource.TotalSeats);
    }
}
