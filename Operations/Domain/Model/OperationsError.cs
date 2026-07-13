namespace eb12258u20241d958.API.Operations.Domain.Model;

/// <summary>Error codes for the Operations bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum OperationsError
{
    None,
    StudentNotFound,
    BusNotFound,
    StudentAlreadyAssigned,
    SiblingOnDifferentBus,
    BusCapacityExceeded,
    InvalidAssignmentData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
