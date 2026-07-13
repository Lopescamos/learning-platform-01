using LetPot.Platform.u20241d958.Shared.Domain.Model.ValueObjects;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Commands;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.ValueObjects;

namespace LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;

/// <summary>DataRecord aggregate root for the Telemetry bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class DataRecord
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>MAC address of the pot that emitted the record.</summary>
    public MacAddress MacAddress { get; private set; }

    /// <summary>Operation mode of the pot.</summary>
    public EOperationMode OperationMode { get; private set; }

    /// <summary>Target humidity level (%). Must be between 40.0 and 90.0.</summary>
    public HumidityLevel TargetHumidityLevel { get; private set; }

    /// <summary>Current humidity level (%). Must be positive.</summary>
    public HumidityLevel CurrentHumidityLevel { get; private set; }

    /// <summary>Operation phase of the pot.</summary>
    public EOperationPhase OperationPhase { get; private set; }

    /// <summary>Timestamp when the record was emitted.</summary>
    public DateTime EmittedAt { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public DataRecord()
    {
        MacAddress = new MacAddress();
        TargetHumidityLevel = new HumidityLevel();
        CurrentHumidityLevel = new HumidityLevel();
    }

    /// <summary>Creates a DataRecord from a <see cref="CreateDataRecordCommand"/>, validating business rules.</summary>
    /// <param name="command">The command containing data record values.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the target humidity level is out of range.</exception>
    /// <exception cref="ArgumentException">Thrown when emittedAt is in the future.</exception>
    public DataRecord(CreateDataRecordCommand command)
    {
        if (command.TargetHumidityLevel < 40.0m || command.TargetHumidityLevel > 90.0m)
            throw new ArgumentOutOfRangeException(nameof(command.TargetHumidityLevel),
                "TargetHumidityLevel must be between 40.0 and 90.0.");
        if (command.EmittedAt > DateTime.Now)
            throw new ArgumentException("EmittedAt cannot be later than the current date.");

        MacAddress = new MacAddress(command.PotMacAddress);
        OperationMode = command.OperationMode;
        TargetHumidityLevel = new HumidityLevel(command.TargetHumidityLevel);
        CurrentHumidityLevel = new HumidityLevel(command.CurrentHumidityLevel);
        OperationPhase = command.OperationPhase;
        EmittedAt = command.EmittedAt;
    }
}
