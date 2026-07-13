
namespace LetPot.Platform.u20241d958.Shared.Domain.Model.Events;

/// <summary>
///     Integration event raised when a new data record is registered in the Telemetry bounded context.
///     Consumed by Allocation to keep the pot's preferred humidity level in sync.
/// </summary>
/// <remarks>Kevin Lopez</remarks>
public class DataRecordRegisteredEvent(string potMacAddress, decimal targetHumidityLevel) : IEvent
{
    /// <summary>MAC address of the pot referenced by the data record.</summary>
    public string PotMacAddress { get; } = potMacAddress;

    /// <summary>Target humidity level registered in the data record.</summary>
    public decimal TargetHumidityLevel { get; } = targetHumidityLevel;
}
