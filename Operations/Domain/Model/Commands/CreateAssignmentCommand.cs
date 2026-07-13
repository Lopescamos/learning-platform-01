namespace eb12258u20241d958.API.Operations.Domain.Model.Commands;

/// <summary>Command to create a new assignment. The busId comes from the request path.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateAssignmentCommand(int StudentId, int BusId);
