namespace eb12258u20241d958.API.Operations.Interfaces.Rest.Resources;

/// <summary>Resource for creating a new assignment. The busId is taken from the request path.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateAssignmentResource(int StudentId);
