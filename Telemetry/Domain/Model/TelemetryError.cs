namespace LetPot.Platform.u20241d958.Telemetry.Domain.Model;

/// <summary>Error codes for the Telemetry bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum TelemetryError
{
    None,
    PotNotFound,
    InvalidMacAddress,
    InvalidTargetHumidityLevel,
    InvalidHumidityLevel,
    InvalidEmittedAt,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
