namespace LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Resources;

/// <summary>Resource returned for a data record (audit fields excluded).</summary>
/// <remarks>Kevin Lopez</remarks>
public record DataRecordResource(
    int Id,
    string PotMacAddress,
    string OperationMode,
    decimal TargetHumidityLevel,
    decimal CurrentHumidityLevel,
    string OperationPhase,
    string EmittedAt);
