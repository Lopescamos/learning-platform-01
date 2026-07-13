namespace eb12258u20241d958.API.Assets.Interfaces.Rest.Resources;

/// <summary>Resource returned for a bus (audit fields excluded).</summary>
/// <remarks>Kevin Lopez</remarks>
public record BusResource(
    int Id,
    string VehiclePlate,
    string FuelTankType,
    int DistrictId,
    int TotalSeats);
