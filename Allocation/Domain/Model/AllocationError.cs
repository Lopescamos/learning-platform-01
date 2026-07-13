namespace LetPot.Platform.u20241d958.Allocation.Domain.Model;

/// <summary>Error codes for the Allocation bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum AllocationError
{
    None,
    PotNotFound,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
