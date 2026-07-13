namespace eb12258u20241d958.API.Assets.Interfaces.Rest.Resources;

/// <summary>Resource for creating a new bus.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateBusResource(
    string VehiclePlate,
    string FuelTankType,
    int DistrictId,
    int TotalSeats);
