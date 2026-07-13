using System.Globalization;
using eb12258u20241d958.API.Operations.Domain.Model.Aggregates;
using eb12258u20241d958.API.Operations.Interfaces.Rest.Resources;

namespace eb12258u20241d958.API.Operations.Interfaces.Rest.Transform;

/// <summary>Converts an <see cref="Assignment"/> entity to an <see cref="AssignmentResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class AssignmentResourceFromEntityAssembler
{
    private const string AssignedAtFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>Maps the entity to a resource.</summary>
    /// <param name="entity">The Assignment entity.</param>
    /// <returns>The mapped resource.</returns>
    public static AssignmentResource ToResourceFromEntity(Assignment entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "Assignment entity cannot be null when converting to resource.");
        return new AssignmentResource(
            entity.Id,
            entity.StudentId,
            entity.BusId,
            entity.AssignedAt.ToString(AssignedAtFormat, CultureInfo.InvariantCulture));
    }
}
