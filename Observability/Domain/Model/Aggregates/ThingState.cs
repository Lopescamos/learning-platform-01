using si730ebu20241d958.API.Observability.Domain.Model.Commands;
using si730ebu20241d958.API.Observability.Domain.Model.ValueObjects;

namespace si730ebu20241d958.API.Observability.Domain.Model.Aggregates;

/// <summary>ThingState aggregate root for the Observability bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class ThingState
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>Reference to the Thing's serial number (from Inventory).</summary>
    public ThingSerialNumber ThingSerialNumber { get; private set; }

    /// <summary>Current operation mode reported (0, 1 or 2).</summary>
    public int CurrentOperationMode { get; private set; }

    /// <summary>Current temperature reading.</summary>
    public decimal CurrentTemperature { get; private set; }

    /// <summary>Current humidity reading.</summary>
    public decimal CurrentHumidity { get; private set; }

    /// <summary>Timestamp when the state was collected.</summary>
    public DateTime CollectedAt { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public ThingState()
    {
        ThingSerialNumber = new ThingSerialNumber();
    }

    /// <summary>Creates a ThingState from a <see cref="CreateThingStateCommand"/>, validating business rules.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when currentOperationMode is out of range.</exception>
    /// <exception cref="ArgumentException">Thrown when collectedAt is in the future.</exception>
    public ThingState(CreateThingStateCommand command)
    {
        if (command.CurrentOperationMode < 0 || command.CurrentOperationMode > 2)
            throw new ArgumentOutOfRangeException(nameof(command.CurrentOperationMode),
                "CurrentOperationMode must be an integer between 0 and 2.");
        if (command.CollectedAt > DateTime.Now)
            throw new ArgumentException("CollectedAt cannot be later than the current date.");

        ThingSerialNumber = new ThingSerialNumber(command.ThingSerialNumber);
        CurrentOperationMode = command.CurrentOperationMode;
        CurrentTemperature = command.CurrentTemperature;
        CurrentHumidity = command.CurrentHumidity;
        CollectedAt = command.CollectedAt;
    }
}
