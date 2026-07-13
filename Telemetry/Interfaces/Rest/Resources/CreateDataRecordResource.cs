namespace LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Resources;

/// <summary>Resource for creating a new data record.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateDataRecordResource(
    string PotMacAddress,
    string OperationMode,
    decimal TargetHumidityLevel,
    decimal CurrentHumidityLevel,
    string OperationPhase,
    string EmittedAt);
