namespace si730ebu20241d958.API.Observability.Domain.Model;

/// <summary>Error codes for the Observability bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum ObservabilityError
{
    None,
    ThingStateNotFound,
    ThingNotFound,
    DuplicateThingStateAtCollectedAt,
    InvalidCurrentOperationMode,
    InvalidCollectedAt,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
