using LetPot.Platform.u20241d958.Telemetry.Domain.Model.ValueObjects;

namespace LetPot.Platform.u20241d958.Telemetry.Domain.Model.Commands;

/// <summary>Command to create a new data record.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateDataRecordCommand(
    string PotMacAddress,
    EOperationMode OperationMode,
    decimal TargetHumidityLevel,
    decimal CurrentHumidityLevel,
    EOperationPhase OperationPhase,
    DateTime EmittedAt);
