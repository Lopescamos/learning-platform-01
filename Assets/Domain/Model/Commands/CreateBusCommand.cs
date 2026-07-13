using eb12258u20241d958.API.Assets.Domain.Model.ValueObjects;

namespace eb12258u20241d958.API.Assets.Domain.Model.Commands;

/// <summary>Command to create a new bus.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateBusCommand(
    string VehiclePlate,
    EFuelTankType FuelTankType,
    int DistrictId,
    int TotalSeats);
