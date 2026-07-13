namespace eb12258u20241d958.API.Operations.Interfaces.Rest.Resources;

/// <summary>Resource returned for an assignment (audit fields excluded).</summary>
/// <remarks>Kevin Lopez</remarks>
public record AssignmentResource(
    int Id,
    int StudentId,
    int BusId,
    string AssignedAt);
