using eb12258u20241d958.API.Operations.Domain.Model.Commands;
using eb12258u20241d958.API.Operations.Interfaces.Rest.Resources;

namespace eb12258u20241d958.API.Operations.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="CreateAssignmentResource"/> and path busId into a <see cref="CreateAssignmentCommand"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreateAssignmentCommandFromResourceAssembler
{
    /// <summary>Maps the resource and path bus id to a command.</summary>
    /// <param name="busId">The bus id taken from the request path.</param>
    /// <param name="resource">The incoming resource.</param>
    /// <returns>The mapped command.</returns>
    public static CreateAssignmentCommand ToCommandFromResource(int busId, CreateAssignmentResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource),
                "CreateAssignmentResource cannot be null when converting to command.");
        return new CreateAssignmentCommand(resource.StudentId, busId);
    }
}
