using si730ebu20241d958.API.Inventory.Domain.Model.Commands;
using si730ebu20241d958.API.Inventory.Domain.Model.ValueObjects;

namespace si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;

/// <summary>Thing aggregate root for the Inventory bounded context (IoT device).</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Thing
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>Auto-generated business identifier (UUID).</summary>
    public SerialNumber SerialNumber { get; private set; }

    /// <summary>Model of the device.</summary>
    public string Model { get; private set; }

    /// <summary>Current operation mode. Defaults to ScheduleDriven.</summary>
    public EOperationMode OperationMode { get; private set; }

    /// <summary>Maximum temperature threshold (decimal between -40.00 and 85.00).</summary>
    public decimal MaximumTemperatureThreshold { get; private set; }

    /// <summary>Minimum humidity threshold (decimal between 0.00 and 100.00).</summary>
    public decimal MinimumHumidityThreshold { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public Thing()
    {
        SerialNumber = new SerialNumber();
        Model = string.Empty;
        OperationMode = EOperationMode.ScheduleDriven;
    }

    /// <summary>Creates a Thing from a <see cref="CreateThingCommand"/>, validating business rules.</summary>
    /// <param name="command">The command containing thing data.</param>
    /// <exception cref="ArgumentException">Thrown when model is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when threshold values are out of range.</exception>
    public Thing(CreateThingCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Model))
            throw new ArgumentException("Model must not be null or empty.");
        if (command.MaximumTemperatureThreshold < -40.00m || command.MaximumTemperatureThreshold > 85.00m)
            throw new ArgumentOutOfRangeException(nameof(command.MaximumTemperatureThreshold),
                "MaximumTemperatureThreshold must be between -40.00 and 85.00.");
        if (command.MinimumHumidityThreshold < 0.00m || command.MinimumHumidityThreshold > 100.00m)
            throw new ArgumentOutOfRangeException(nameof(command.MinimumHumidityThreshold),
                "MinimumHumidityThreshold must be between 0.00 and 100.00.");

        SerialNumber = SerialNumber.NewSerialNumber();
        Model = command.Model;
        OperationMode = EOperationMode.ScheduleDriven;
        MaximumTemperatureThreshold = command.MaximumTemperatureThreshold;
        MinimumHumidityThreshold = command.MinimumHumidityThreshold;
    }

    /// <summary>Updates the operation mode of the Thing.</summary>
    /// <param name="operationMode">The new operation mode.</param>
    public void UpdateOperationMode(EOperationMode operationMode)
    {
        OperationMode = operationMode;
    }
}
