using eb12258u20241d958.API.Assets.Domain.Model.Commands;
using eb12258u20241d958.API.Assets.Domain.Model.ValueObjects;

namespace eb12258u20241d958.API.Assets.Domain.Model.Aggregates;

/// <summary>Bus aggregate root for the Assets bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Bus
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>Vehicle plate of the bus.</summary>
    public VehiclePlate VehiclePlate { get; private set; }

    /// <summary>Fuel tank type of the bus.</summary>
    public EFuelTankType FuelTankType { get; private set; }

    /// <summary>District the bus belongs to. Valid values: 1, 2 or 3.</summary>
    public int DistrictId { get; private set; }

    /// <summary>Total number of seats. Must be between 20 and 40.</summary>
    public int TotalSeats { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public Bus()
    {
        VehiclePlate = new VehiclePlate();
    }

    /// <summary>Creates a Bus from a <see cref="CreateBusCommand"/>, validating business rules.</summary>
    /// <param name="command">The command containing bus values.</param>
    /// <exception cref="ArgumentException">Thrown when the vehicle plate format or district id is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when total seats is out of the allowed range.</exception>
    public Bus(CreateBusCommand command)
    {
        if (command.DistrictId is < 1 or > 3)
            throw new ArgumentException("DistrictId must be 1, 2 or 3.");
        if (command.TotalSeats is < 20 or > 40)
            throw new ArgumentOutOfRangeException(nameof(command.TotalSeats),
                "TotalSeats must be an integer between 20 and 40.");

        VehiclePlate = new VehiclePlate(command.VehiclePlate);
        FuelTankType = command.FuelTankType;
        DistrictId = command.DistrictId;
        TotalSeats = command.TotalSeats;
    }
}
